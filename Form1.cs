
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HerracSatis
{
    public partial class Form1 : Form
    {
        // Hərracın müddəti (saniyə).
        private int HerracMuddeti = 30;
        // Satış və hərrac əməliyyatlarının siyahısı.
        private readonly List<string> emeliyyatlar = new List<string>();
        // Bütün əməliyyatlardan əldə olunan gəlir.
        private decimal umumiGelir;
        // Hərracın cari qiyməti.
        private decimal cariQiymet;
        // Ən yüksək təklifi verən alıcı.
        private string lider;
        // Hazırda hərracda olan məhsul.
        private Lot aktivLot;
        // Hərracın bitməsinə qalan saniyələr.
        private int qalanVaxt;

        // Formun dizayn elementlərini hazırlayan konstruktor.
        public Form1()
        {
            InitializeComponent();
        }

        // Tam ekran rejiminin aktiv olub-olmaması.
        private bool tamEkran = false;

        // F11 ilə tam ekranı açır və bağlayır, ESC ilə çıxır.
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F11 && !(e.KeyCode == Keys.Escape && tamEkran))
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            if (!tamEkran)
            {
                Rectangle ekran = Screen.FromControl(this).Bounds;
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                Bounds = ekran;
                tamEkran = true;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = FormWindowState.Maximized;
                tamEkran = false;
            }
        }

        // Proqram açılarkən nümunə məhsulları və lotları yükləyir.
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbKateqoriya.SelectedIndex = 0;
            cmbOdenis.SelectedIndex = 0;
            dgvMehsul.Rows.Add("Noutbuk", "Elektronika", 1450.00m, 6);
            dgvMehsul.Rows.Add("Qədim saat", "Antikvar", 380.00m, 2);
            dgvMehsul.Rows.Add("Yazı masası", "Mebel", 220.00m, 4);
            lstLotlar.Items.Add(new Lot("Qarabağ xalçası", 900m));
            lstLotlar.Items.Add(new Lot("Yağlı boya tablo", 500m));
            lstLotlar.SelectedIndex = 0;
        }

        // ---------- Menyu və status ----------
        // Menyu seçimini status sətrində göstərir.
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Status(e.ClickedItem.Text + " menyusu açıldı");
        }

        // Fayl menyusunda hesabat saxlama seçimini idarə edir.
        private void miFayl_Click(object sender, EventArgs e)
        {
            miSaxla.Enabled = emeliyyatlar.Count > 0;
        }

        // Hesabatı saxlamaq üçün fayl dialoqunu açır.
        private void miSaxla_Click(object sender, EventArgs e)
        {
            dlgSaxla.ShowDialog(this);
        }

        // Çıxış menyusu – proqramı bağlayır.
        private void miCixis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Əməliyyatları və gəliri mətn faylına yazır.
        private void dlgSaxla_FileOk(object sender, CancelEventArgs e)
        {
            try
            {
                var metn = new List<string>(emeliyyatlar);
                metn.Add("Ümumi gəlir: " + umumiGelir.ToString("N2") + " AZN");
                File.WriteAllLines(dlgSaxla.FileName, metn, Encoding.UTF8);
                Status("Hesabat saxlanıldı");
            }
            catch (Exception xeta)
            {
                e.Cancel = true;
                Xeberdarliq("Fayl saxlanılmadı: " + xeta.Message);
            }
        }

        // Status sətrində tarix və saatı göstərən ipucu yaradır.
        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            e.ClickedItem.ToolTipText = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        // Status mətnini Hazırdır olaraq dəyişir.
        private void tslStatus_Click(object sender, EventArgs e)
        {
            Status("Hazırdır");
        }

        // ---------- Başlıq və tablar ----------

        // Başlıq yazısı – proqram haqqında məlumat açır.
        private void lblBaslig_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hərrac və Satış Sistemi", "Proqram haqqında");
        }

        // Satış və hərrac tabları arasında keçidi göstərir.
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status(tabControl1.SelectedTab.Text + " bölməsi");
        }

        // Satış tabında məhsul seçimini təmizləyir.
        private void tabSatis_Click(object sender, EventArgs e)
        {
            dgvMehsul.ClearSelection();
        }

        // Hərrac tabında tarixçə seçimini təmizləyir.
        private void tabHerrac_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in lvTarix.Items) item.Selected = false;
        }

        // ---------- Satış: məhsul məlumatları ----------
        // Məhsul idarəetməsi bölməsinə daxil olduqda məlumat verir.
        private void grpMehsul_Enter(object sender, EventArgs e)
        {
            Status("Yeni məhsulun məlumatlarını daxil edin");
        }

        // Məhsulun adı yazısına basanda ad xanasına keçir.
        private void lblAd_Click(object sender, EventArgs e)
        {
            txtAd.Focus();
        }

        // Məhsul adı TextBox-u dəyişəndə fon rəngini bərpa edir.
        private void txtAd_TextChanged(object sender, EventArgs e)
        {
            txtAd.BackColor = SystemColors.Window;
        }

        // Kateqoriya yazısına basanda seçim siyahısını açır.
        private void lblKateqoriya_Click(object sender, EventArgs e)
        {
            cmbKateqoriya.DroppedDown = true;
        }

        // Kateqoriya ComboBox-u – seçimi statusda göstərir.
        private void cmbKateqoriya_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status("Kateqoriya: " + cmbKateqoriya.Text);
        }

        // Qiymət yazısına basanda qiymət xanasına keçir.
        private void lblQiymet_Click(object sender, EventArgs e)
        {
            nudQiymet.Focus();
        }

        // Qiymət NumericUpDown-u – qiyməti statusda göstərir.
        private void nudQiymet_ValueChanged(object sender, EventArgs e)
        {
            Status("Qiymət: " + nudQiymet.Value.ToString("N2") + " AZN");
        }

        // Stok yazısına basanda stok xanasına keçir.
        private void lblStok_Click(object sender, EventArgs e)
        {
            nudStok.Focus();
        }

        // Stok NumericUpDown-u – məhsul sayını statusda göstərir.
        private void nudStok_ValueChanged(object sender, EventArgs e)
        {
            Status("Stok sayı: " + nudStok.Value);
        }

        // ---------- Satış: əməliyyatlar ----------
        // Məhsul əlavə et düyməsi – yeni məhsulu cədvələ yazır.
        private void btnElave_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            if (ad == "" || nudQiymet.Value <= 0 || nudStok.Value <= 0)
            {
                if (ad == "") txtAd.BackColor = Color.MistyRose;
                Xeberdarliq("Ad, qiymət və stok sayını düzgün daxil edin.");
                return;
            }
            txtAxtar.Clear();
            dgvMehsul.Rows.Add(ad, cmbKateqoriya.Text, nudQiymet.Value, (int)nudStok.Value);
            txtAd.Clear();
            nudQiymet.Value = 0;
            nudStok.Value = 0;
            Status(ad + " əlavə edildi");
        }

        // Məhsulu sil düyməsi – təsdiqdən sonra seçilmiş məhsulu silir.
        private void btnSil_Click(object sender, EventArgs e)
        {
            DataGridViewRow setir = SecilmisMehsul();
            if (setir == null) return;
            if (MessageBox.Show("Məhsul silinsin?", "Təsdiq", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvMehsul.Rows.Remove(setir);
                Status("Məhsul silindi");
            }
        }

        // Hərraca çıxar düyməsi – stokdan bir məhsulu hərraca göndərir.
        private void btnHerraca_Click(object sender, EventArgs e)
        {
            DataGridViewRow setir = SecilmisMehsul();
            if (setir == null || !StokAzalt(setir, 1)) return;
            var lot = new Lot((string)setir.Cells["colAd"].Value, (decimal)setir.Cells["colQiymet"].Value);
            lstLotlar.Items.Add(lot);
            Status(lot.Ad + " hərraca çıxarıldı");
        }

        // Məhsul cədvəlində basılan sətrin adını göstərir.
        private void dgvMehsul_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Status("Seçildi: " + dgvMehsul.Rows[e.RowIndex].Cells["colAd"].Value);
        }

        // Alış sayı yazısına basanda say xanasına keçir.
        private void lblSatisSay_Click(object sender, EventArgs e)
        {
            nudSatisSay.Focus();
        }

        // Alış sayı dəyişəndə AL düyməsini və yekun məbləği yeniləyir.
        private void nudSatisSay_ValueChanged(object sender, EventArgs e)
        {
            btnSat.Text = "AL (" + nudSatisSay.Value + " ədəd)";
            SatisHesabla();
        }

        // AL düyməsi – alış, endirim, stok, gəlir və bildirişi idarə edir.
        private void btnSat_Click(object sender, EventArgs e)
        {
            DataGridViewRow setir = SecilmisMehsul();
            int say = (int)nudSatisSay.Value;
            if (setir == null) return;
            if (txtMusteri.Text.Trim() == "") { Xeberdarliq("Alıcının adını daxil edin."); return; }
            decimal mebleg = Math.Round((decimal)setir.Cells["colQiymet"].Value * say * (100 - nudEndirim.Value) / 100, 2);
            if (!StokAzalt(setir, say)) return;
            GelirElaveEt("Satış: " + setir.Cells["colAd"].Value + " x " + say + ", alıcı: " + txtMusteri.Text.Trim() + ", " + cmbOdenis.Text, mebleg);
            lstBildiris.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") + " | Alış tamamlandı");
            lstBildiris.Items.Insert(1, "Alıcı: " + txtMusteri.Text.Trim());
            lstBildiris.Items.Insert(2, "Məhsul: " + setir.Cells["colAd"].Value);
            lstBildiris.Items.Insert(3, "Say: " + say + " | Endirim: " + nudEndirim.Value + "%");
            lstBildiris.Items.Insert(4, "Ödəniş: " + cmbOdenis.Text);
            lstBildiris.Items.Insert(5, "Yekun: " + mebleg.ToString("N2") + " AZN");
            lstBildiris.Items.Insert(6, "--------------------------------");
            lblBildiris.Text = "Alış uğurla tamamlandı!";
            nudStok.Value = Convert.ToDecimal(setir.Cells["colStok"].Value);
            SatisHesabla();
        }

        // Alış bildirişləri panelini açır və bağlayır.
        private void btnBildirisAcBagla_Click(object sender, EventArgs e)
        {
            grpBildiris.Visible = !grpBildiris.Visible;
            if (grpBildiris.Visible)
                btnBildirisAcBagla.Text = "Bildirişləri bağla";
            else
                btnBildirisAcBagla.Text = "Bildirişləri aç";
        }

        // Bildiriş siyahısını təmizləyir.
        private void btnBildirisTemizle_Click(object sender, EventArgs e)
        {
            lstBildiris.Items.Clear();
            lblBildiris.Text = "Bildiriş yoxdur";
            Status("Bildirişlər təmizləndi");
        }

        // Seçilmiş alış bildirişini statusda göstərir.
        private void lstBildiris_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBildiris.SelectedItem != null)
                Status(lstBildiris.SelectedItem.ToString());
        }

        // Ümumi gəlir yazısı – əməliyyat hesabatını göstərir.
        private void lblCem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Əməliyyat sayı: " + emeliyyatlar.Count + "\n" + lblCem.Text, "Hesabat");
        }

        // Axtarış TextBox-u – məhsulları ad və kateqoriyaya görə süzür.
        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            dgvMehsul.CurrentCell = null;
            foreach (DataGridViewRow r in dgvMehsul.Rows)
                r.Visible = (r.Cells["colAd"].Value.ToString() + " " + r.Cells["colKateqoriya"].Value.ToString()).IndexOf(txtAxtar.Text, StringComparison.CurrentCultureIgnoreCase) >= 0;
            dgvMehsul.ClearSelection();
            SatisHesabla();
        }
        // Axtarış mətnini təmizləyir.
        private void btnAxtarTemizle_Click(object sender, EventArgs e) { txtAxtar.Clear(); txtAxtar.Focus(); }
        // Seçilmiş məhsulun məlumatlarını yeniləyir.
        private void btnMehsulYenile_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = SecilmisMehsul();
            if (r == null) return;
            if (txtAd.Text.Trim() == "" || nudQiymet.Value <= 0) { Xeberdarliq("Ad və qiyməti yoxlayın."); return; }
            r.Cells["colAd"].Value = txtAd.Text.Trim();
            r.Cells["colKateqoriya"].Value = cmbKateqoriya.Text;
            r.Cells["colQiymet"].Value = nudQiymet.Value;
            r.Cells["colStok"].Value = (int)nudStok.Value;
            SatisHesabla(); Status("Məhsul yeniləndi");
        }
        // Məhsul seçimini, adını, qiymətini və stok xanasını təmizləyir.
        private void btnFormaTemizle_Click(object sender, EventArgs e) { dgvMehsul.ClearSelection(); txtAd.Clear(); nudQiymet.Value = 0; nudStok.Value = 0; }
        // Satış alıcısının adı dəyişəndə statusu yeniləyir.
        private void txtMusteri_TextChanged(object sender, EventArgs e) { Status("Alıcı: " + txtMusteri.Text); }
        // Ödəniş üsulu ComboBox-u – seçilmiş üsulu göstərir.
        private void cmbOdenis_SelectedIndexChanged(object sender, EventArgs e) { Status("Ödəniş: " + cmbOdenis.Text); }
        // Endirim faizi dəyişəndə yekun ödənişi hesablayır.
        private void nudEndirim_ValueChanged(object sender, EventArgs e) { SatisHesabla(); }
        // Seçilmiş məhsulun məlumatlarını idarəetmə xanalarına gətirir.
        private void dgvMehsul_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMehsul.SelectedRows.Count > 0 && dgvMehsul.SelectedRows[0].Cells["colAd"].Value != null)
            {
                DataGridViewRow r = dgvMehsul.SelectedRows[0];
                txtAd.Text = Convert.ToString(r.Cells["colAd"].Value);
                cmbKateqoriya.SelectedItem = r.Cells["colKateqoriya"].Value;
                nudQiymet.Value = Convert.ToDecimal(r.Cells["colQiymet"].Value);
                nudStok.Value = Convert.ToDecimal(r.Cells["colStok"].Value);
            }
            SatisHesabla();
        }
        // Qiymət, say və endirim əsasında yekun ödənişi hesablayır.
        private void SatisHesabla()
        {
            if (lblYekun == null || dgvMehsul == null || nudEndirim == null) return;
            decimal cem = 0;
            lblSecim.Text = "Məhsul seçilməyib";
            if (dgvMehsul.SelectedRows.Count > 0)
            {
                DataGridViewRow r = dgvMehsul.SelectedRows[0];
                cem = Convert.ToDecimal(r.Cells["colQiymet"].Value) * nudSatisSay.Value * (100 - nudEndirim.Value) / 100;
                lblSecim.Text = Convert.ToString(r.Cells["colAd"].Value) + " | Stok: " + r.Cells["colStok"].Value;
            }
            lblYekun.Text = cem.ToString("N2") + " AZN";
        }

        // ---------- Hərrac ----------
        // Lotların idarə edilməsi bölməsində seçim üçün məlumat verir.
        private void grpLot_Enter(object sender, EventArgs e)
        {
            Status("Siyahıdan lot seçin");
        }

        // Lot seçiləndə onun müddətini və qiymətini göstərir.
        private void lstLotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            var lot = lstLotlar.SelectedItem as Lot;
            if (aktivLot != null || lot == null) return;
            nudMuddet.Value = lot.Muddet;
            QiymetiGoster(lot.Qiymet);
            lblLider.Text = "Lider: yoxdur";
        }

        // Canlı hərrac bölməsinə daxil olduqda məlumat verir.
        private void grpTeklif_Enter(object sender, EventArgs e)
        {
            Status("Hərracı başladın, sonra təklif verin");
        }

        // Cari qiymət yazısına basanda təklif xanasına keçir.
        private void lblCariQiymet_Click(object sender, EventArgs e)
        {
            nudTeklif.Focus();
        }

        // Liderin adını statusda göstərir.
        private void lblLider_Click(object sender, EventArgs e)
        {
            Status(lblLider.Text);
        }

        // Qalan vaxtı statusda göstərir.
        private void lblVaxt_Click(object sender, EventArgs e)
        {
            Status(lblVaxt.Text);
        }

        // ProgressBar – vaxt yenilənməsi haqqında məlumat verir.
        private void prgVaxt_Click(object sender, EventArgs e)
        {
            Status("Vaxtın yenilənməsi seçimdən asılıdır");
        }

        // Hərracı başlat düyməsi – seçilmiş lot üçün taymeri başladır.
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            var lot = lstLotlar.SelectedItem as Lot;
            if (lot == null)
            {
                Xeberdarliq("Əvvəlcə lot seçin.");
                return;
            }
            aktivLot = lot;
            lider = null;
            lvTarix.Items.Clear();
            lblLider.Text = "Lider: yoxdur";
            QiymetiGoster(lot.Qiymet);
            HerracMuddeti = lot.Muddet;
            prgVaxt.Maximum = HerracMuddeti;
            VaxtiGoster(HerracMuddeti);
            lblNetice.Text = "Hərrac davam edir";
            HerracVeziyyeti(true);
            tmrHerrac.Start();
            Status(lot.Ad + " üçün hərrac başladı");
        }

        // Hərracı bitir düyməsi – hərracı yekunlaşdırır.
        private void btnBitir_Click(object sender, EventArgs e)
        {
            HerraciBitir();
        }

        // Hərrac alıcısı yazısına basanda ad xanasına keçir.
        private void lblAlici_Click(object sender, EventArgs e)
        {
            txtAlici.Focus();
        }

        // Hərrac alıcısının adı dəyişəndə fon rəngini bərpa edir.
        private void txtAlici_TextChanged(object sender, EventArgs e)
        {
            txtAlici.BackColor = SystemColors.Window;
        }

        // Təklif yazısına basanda məbləğ xanasına keçir.
        private void lblTeklif_Click(object sender, EventArgs e)
        {
            nudTeklif.Focus();
        }

        // Təklif məbləği dəyişəndə düymənin yazısını yeniləyir.
        private void nudTeklif_ValueChanged(object sender, EventArgs e)
        {
            btnTeklif.Text = "Təklif ver: " + nudTeklif.Value.ToString("N2") + " AZN";
        }

        // Təklif ver düyməsi – qiyməti, lideri və tarixçəni yeniləyir.
        private void btnTeklif_Click(object sender, EventArgs e)
        {
            if (aktivLot == null) return;
            string alici = txtAlici.Text.Trim();
            if (alici == "")
            {
                txtAlici.BackColor = Color.MistyRose;
                Xeberdarliq("Alıcının adını yazın.");
                return;
            }
            if (nudTeklif.Value <= cariQiymet)
            {
                Xeberdarliq("Təklif cari qiymətdən böyük olmalıdır.");
                return;
            }
            lider = alici;
            lblLider.Text = "Lider: " + lider;
            var setir = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
            setir.SubItems.Add(alici);
            setir.SubItems.Add(nudTeklif.Value.ToString("N2"));
            lvTarix.Items.Insert(0, setir);
            QiymetiGoster(nudTeklif.Value);
            if (chkVaxt.Checked) VaxtiGoster(HerracMuddeti);
        }

        // Təklif tarixçəsində seçilən alıcını və məbləği göstərir.
        private void lvTarix_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvTarix.SelectedItems.Count == 0) return;
            ListViewItem s = lvTarix.SelectedItems[0];
            Status(s.SubItems[1].Text + " — " + s.SubItems[2].Text + " AZN");
        }

        // Timer – hər saniyə vaxtı azaldır, sıfırda hərracı bitirir.
        private void tmrHerrac_Tick(object sender, EventArgs e)
        {
            VaxtiGoster(qalanVaxt - 1);
            if (qalanVaxt == 0) HerraciBitir();
        }

        // Yeni lot adı yazısına basanda ad xanasına keçir.
        private void lblYeniLot_Click(object sender, EventArgs e)
        {
            txtYeniLot.Focus();
        }

        // Yeni lotun adını statusda göstərir.
        private void txtYeniLot_TextChanged(object sender, EventArgs e)
        {
            Status("Lot adı: " + txtYeniLot.Text);
        }

        // Başlanğıc qiyməti yazısına basanda qiymət xanasına keçir.
        private void lblStartQiymet_Click(object sender, EventArgs e)
        {
            nudStartQiymet.Focus();
        }

        // Lotun başlanğıc qiymətini statusda göstərir.
        private void nudStartQiymet_ValueChanged(object sender, EventArgs e)
        {
            Status("Başlanğıc qiyməti: " + nudStartQiymet.Value);
        }

        // Müddət yazısına basanda saniyə xanasına keçir.
        private void lblMuddet_Click(object sender, EventArgs e)
        {
            nudMuddet.Focus();
        }

        // Seçilmiş hərrac müddətini statusda göstərir.
        private void nudMuddet_ValueChanged(object sender, EventArgs e)
        {
            Status("Seçilmiş müddət: " + nudMuddet.Value + " san");
        }

        // Yeni lot əlavə et düyməsi – ad, qiymət və müddəti siyahıya yazır.
        private void btnLotElave_Click(object sender, EventArgs e)
        {
            if (aktivLot != null) return;
            if (txtYeniLot.Text.Trim() == "") { Xeberdarliq("Məhsulun adını yazın."); return; }
            lstLotlar.Items.Add(new Lot(txtYeniLot.Text.Trim(), nudStartQiymet.Value, (int)nudMuddet.Value));
            lstLotlar.SelectedIndex = lstLotlar.Items.Count - 1;
            txtYeniLot.Clear();
            Status("Yeni lot əlavə edildi");
        }

        // Seçilmiş lotu təsdiqdən sonra silir.
        private void btnLotSil_Click(object sender, EventArgs e)
        {
            if (aktivLot != null || lstLotlar.SelectedItem == null) return;
            if (MessageBox.Show("Lot silinsin?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes) { lstLotlar.Items.Remove(lstLotlar.SelectedItem); Status("Lot silindi"); }
        }

        // Seçilmiş lotun müddətini yeniləyir.
        private void btnLotYenile_Click(object sender, EventArgs e)
        {
            Lot lot = lstLotlar.SelectedItem as Lot;
            if (lot == null || aktivLot != null) return;
            lot.Muddet = (int)nudMuddet.Value;
            Status("Müddət yeniləndi");
        }

        // Təklif tarixçəsinin başlığı – təklif sayını göstərir.
        private void lblTarixBasliq_Click(object sender, EventArgs e)
        {
            Status("Təklif sayı: " + lvTarix.Items.Count);
        }

        // Hərrac nəticəsini mesaj pəncərəsində göstərir.
        private void lblNetice_Click(object sender, EventArgs e)
        {
            MessageBox.Show(lblNetice.Text, "Nəticə");
        }

        // Cari qiymətə 50 AZN əlavə edərək təklif hazırlayır.
        private void btnSurətli_Click(object sender, EventArgs e)
        {
            nudTeklif.Value = Math.Min(nudTeklif.Maximum, cariQiymet + 50);
        }

        // Hərrac alıcısının adını təmizləyir.
        private void btnAliciTemizle_Click(object sender, EventArgs e)
        {
            txtAlici.Clear();
            txtAlici.Focus();
        }

        // CheckBox – təklifdən sonra vaxtın yenilənməsi seçimini göstərir.
        private void chkVaxt_CheckedChanged(object sender, EventArgs e)
        {
            Status(chkVaxt.Checked ? "Vaxt yenilənəcək" : "Vaxt sabit qalacaq");
        }

        // ---------- Köməkçi metodlar ----------
        // Taymeri dayandırır, qalibi müəyyən edir və gəliri qeyd edir.
        private void HerraciBitir()
        {
            if (aktivLot == null) return;
            tmrHerrac.Stop();
            Lot lot = aktivLot;
            string qalib = lider;
            aktivLot = null;
            HerracVeziyyeti(false);

            if (qalib == null)
            {
                lblNetice.Text = "Satılmadı: " + lot.Ad;
                MessageBox.Show("Təklif olmadı, lot satılmadı.", lot.Ad);
                return;
            }
            GelirElaveEt("Hərrac: " + lot.Ad + ", qalib " + qalib, cariQiymet);
            lblNetice.Text = "Qalib: " + qalib + " | " + cariQiymet.ToString("N2") + " AZN";
            lstLotlar.Items.Remove(lot);
            MessageBox.Show("Qalib: " + qalib + "\nMəbləğ: " + cariQiymet.ToString("N2") + " AZN", lot.Ad);
        }

        // Hərracın vəziyyətinə görə düymələri aktiv və passiv edir.
        private void HerracVeziyyeti(bool aktiv)
        {
            lstLotlar.Enabled = !aktiv;
            btnBaslat.Enabled = !aktiv;
            btnBitir.Enabled = aktiv;
            btnTeklif.Enabled = aktiv;
            btnSurətli.Enabled = aktiv;
            btnAliciTemizle.Enabled = aktiv;
            btnLotElave.Enabled = btnLotSil.Enabled = btnLotYenile.Enabled = nudMuddet.Enabled = !aktiv;
        }

        // Cari qiyməti göstərir və növbəti təklif məbləğini hazırlayır.
        private void QiymetiGoster(decimal qiymet)
        {
            cariQiymet = qiymet;
            lblCariQiymet.Text = qiymet.ToString("N2") + " AZN";
            nudTeklif.Value = Math.Min(qiymet + 10, nudTeklif.Maximum);
        }

        // Qalan vaxtı və ProgressBar göstəricisini yeniləyir.
        private void VaxtiGoster(int saniye)
        {
            qalanVaxt = Math.Max(saniye, 0);
            prgVaxt.Value = qalanVaxt;
            lblVaxt.Text = "Qalan vaxt: " + qalanVaxt + " san";
        }

        // Cədvəldə seçilmiş məhsulu qaytarır.
        private DataGridViewRow SecilmisMehsul()
        {
            if (dgvMehsul.SelectedRows.Count > 0) return dgvMehsul.SelectedRows[0];
            Xeberdarliq("Cədvəldən məhsul seçin.");
            return null;
        }

        // Stoku yoxlayır və alınan məhsul sayını çıxır.
        private bool StokAzalt(DataGridViewRow setir, int say)
        {
            int stok = (int)setir.Cells["colStok"].Value;
            if (say > stok)
            {
                Xeberdarliq("Stokda kifayət qədər məhsul yoxdur.");
                return false;
            }
            setir.Cells["colStok"].Value = stok - say;
            return true;
        }

        // Gəliri artırır və əməliyyatı hesabat siyahısına əlavə edir.
        private void GelirElaveEt(string aciqlama, decimal mebleg)
        {
            umumiGelir += mebleg;
            string qeyd = aciqlama + " — " + mebleg.ToString("N2") + " AZN";
            emeliyyatlar.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "  " + qeyd);
            lblCem.Text = "Ümumi gəlir: " + umumiGelir.ToString("N2") + " AZN";
            Status(qeyd);
        }

        // Aşağı status sətrinə məlumat yazır.
        private void Status(string metn)
        {
            tslStatus.Text = metn;
        }

        // Xəbərdarlıq mesajı göstərir.
        private void Xeberdarliq(string metn)
        {
            MessageBox.Show(metn, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Bu sinif Form1-dən sonra qalmalıdır, əks halda dizayner açılmır
    public class Lot
    {
        // Lotun adı.
        public string Ad { get; private set; }
        // Lotun başlanğıc qiyməti.
        public decimal Qiymet { get; private set; }

        // Lotun hərrac müddəti.
        public int Muddet { get; set; }
        // Yeni lot obyektini yaradır.
        public Lot(string ad, decimal qiymet, int muddet = 30)
        {
            Ad = ad;
            Qiymet = qiymet;
            Muddet = muddet;
        }

        // Lotun adını və qiymətini siyahıda göstərmək üçün mətnə çevirir.
        public override string ToString()
        {
            return Ad + " (" + Qiymet.ToString("N2") + " AZN)";
        }
    }
}
