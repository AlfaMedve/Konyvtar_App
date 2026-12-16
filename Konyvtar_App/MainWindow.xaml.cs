using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace Konyvtar_App
{
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password=;database=konyvtar_db;";
        List<string> mufaj = new List
    <string>();
        int kivalasztottId = -1;
        DataGrid dg_konyvek;

        public MainWindow()
        {
            InitializeComponent();
            dg_konyvek = ((Grid)this.Content).Children.OfType
        <DataGrid>().FirstOrDefault();
            if (dg_konyvek != null)
            {
                dg_konyvek.AutoGeneratingColumn += dg_konyvek_AutoGeneratingColumn;
                dg_konyvek.SelectionChanged += dg_konyvek_SelectionChanged;
            }

            MufajokBetoltese();
            AdatokBetoltese();
        }

        private bool szamE(string szoveg)
        {
            return int.TryParse(szoveg, out _);
        }
        private void AdatokBetoltese()
        {
            if (dg_konyvek == null) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "SELECT id, cim AS `Cím`, szerzo AS `Szerző`, ev AS `Kiadás éve`, mufaj AS `Műfaj`, elerheto AS `Kölcsönözhető-e` FROM konyvek WHERE cim LIKE @cim";

                    if (cbx_mufajKeres.SelectedItem != null && cbx_mufajKeres.SelectedItem.ToString() != "Mind")
                    {
                        sql += " AND mufaj = @mufaj";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cim", "%" + tbx_cimKeres.Text + "%");

                        if (cbx_mufajKeres.SelectedItem != null && cbx_mufajKeres.SelectedItem.ToString() != "Mind")
                        {
                            cmd.Parameters.AddWithValue("@mufaj", cbx_mufajKeres.SelectedItem.ToString());
                        }

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dg_konyvek.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az adatok betöltésekor: " + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void dg_konyvek_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "id")
            {
                e.Cancel = true;
            }
        }

        private void MufajokBetoltese()
        {
            mufaj.Clear();
            cbx_mufaj.Items.Clear();
            cbx_mufajKeres.Items.Clear();
            cbx_mufajKeres.Items.Add("Mind");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "SELECT DISTINCT mufaj FROM konyvek WHERE mufaj IS NOT NULL ORDER BY mufaj";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string m = reader.GetString("mufaj");
                            mufaj.Add(m);
                            cbx_mufaj.Items.Add(m);
                            cbx_mufajKeres.Items.Add(m);
                        }
                    }
                }
                cbx_mufajKeres.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a műfajok betöltésekor: " + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool UrlapEllenorzes()
        {
            if (string.IsNullOrWhiteSpace(tbx_cim.Text) ||
                string.IsNullOrWhiteSpace(tbx_szerzo.Text) ||
                string.IsNullOrWhiteSpace(tbx_kiadaseve.Text) ||
                cbx_mufaj.SelectedItem == null)
            {
                MessageBox.Show("Minden mező kitöltése kötelező!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!szamE(tbx_kiadaseve.Text))
            {
                MessageBox.Show("A kiadás éve csak egész szám lehet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void UrlapUrites()
        {
            tbx_cim.Text = "";
            tbx_szerzo.Text = "";
            tbx_kiadaseve.Text = "";
            cbx_mufaj.SelectedIndex = -1;
            ckx_kolcsonzo.IsChecked = false;
            kivalasztottId = -1;
            if (dg_konyvek != null)
            {
                dg_konyvek.SelectedItem = null;
            }
        }
        private void btn_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            if (!UrlapEllenorzes()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO konyvek (cim, szerzo, ev, mufaj, elerheto) VALUES (@cim, @szerzo, @ev, @mufaj, @elerheto)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cim", tbx_cim.Text);
                        cmd.Parameters.AddWithValue("@szerzo", tbx_szerzo.Text);
                        cmd.Parameters.AddWithValue("@ev", int.Parse(tbx_kiadaseve.Text));
                        cmd.Parameters.AddWithValue("@mufaj", cbx_mufaj.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@elerheto", ckx_kolcsonzo.IsChecked == true ? 1 : 0);

                        int sorok = cmd.ExecuteNonQuery();
                        if (sorok > 0)
                        {
                            MessageBox.Show("A könyv rögzítése sikeresen megtörtént!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                            UrlapUrites();
                            MufajokBetoltese();
                            AdatokBetoltese();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a rögzítés során: " + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void dg_konyvek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg_konyvek.SelectedItem is DataRowView sor)
            {
                kivalasztottId = Convert.ToInt32(sor["id"]);
                tbx_cim.Text = sor["Cím"].ToString();
                tbx_szerzo.Text = sor["Szerző"].ToString();
                tbx_kiadaseve.Text = sor["Kiadás éve"].ToString();
                cbx_mufaj.SelectedItem = sor["Műfaj"].ToString();
                ckx_kolcsonzo.IsChecked = sor["Kölcsönözhető-e"] != DBNull.Value && Convert.ToBoolean(sor["Kölcsönözhető-e"]);
            }
        }
        private void btn_modositas_Click(object sender, RoutedEventArgs e)
        {
            if (kivalasztottId == -1)
            {
                MessageBox.Show("Nincs kiválasztott könyv a módosításhoz!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!UrlapEllenorzes()) return;

            MessageBoxResult valasz = MessageBox.Show("Biztosan módosítani szeretnéd a kiválasztott könyv adatait?", "Megerősítés", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (valasz != MessageBoxResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "UPDATE konyvek SET cim = @cim, szerzo = @szerzo, ev = @ev, mufaj = @mufaj, elerheto = @elerheto WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cim", tbx_cim.Text);
                        cmd.Parameters.AddWithValue("@szerzo", tbx_szerzo.Text);
                        cmd.Parameters.AddWithValue("@ev", int.Parse(tbx_kiadaseve.Text));
                        cmd.Parameters.AddWithValue("@mufaj", cbx_mufaj.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@elerheto", ckx_kolcsonzo.IsChecked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@id", kivalasztottId);

                        int sorok = cmd.ExecuteNonQuery();
                        if (sorok > 0)
                        {
                            MessageBox.Show("A könyv adatainak módosítása sikeres!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                            UrlapUrites();
                            MufajokBetoltese();
                            AdatokBetoltese();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a módosítás során: " + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void tbx_cimKeres_TextChanged(object sender, TextChangedEventArgs e)
        {
            AdatokBetoltese();
        }
        private void cbx_mufajKeres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AdatokBetoltese();
        }
        private void btn_urlap_Click(object sender, RoutedEventArgs e)
        {
            UrlapUrites();
            tbx_cimKeres.Text = "";
            cbx_mufajKeres.SelectedIndex = 0;
            AdatokBetoltese();
        }

        private void tbx_cim_TextChanged(object sender, TextChangedEventArgs e) { }
        private void tbx_szerzo_TextChanged(object sender, TextChangedEventArgs e) { }
        private void tbx_kiadaseve_TextChanged(object sender, TextChangedEventArgs e) { }
        private void cbx_mufaj_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void ckx_kolcsonzo_Checked(object sender, RoutedEventArgs e) { }
    }
}