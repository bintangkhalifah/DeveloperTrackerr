using System.Diagnostics;

namespace DeveloperTrackerr;



public partial class Form1 : Form

{

    private readonly DeveloperRepository repo = new(

        "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=DeveloperTracker");

    private int idTerpilih = 0;



    public Form1()

    {

        InitializeComponent();

        Load += (s, e) => Coba(MuatAwal);

        btnInsert.Click += (s, e) => Coba(Tambah);

        btnUpdate.Click += (s, e) => Coba(Ubah);

        btnDelete.Click += (s, e) => Coba(Hapus);

        dgv.CellClick += (s, e) => Coba(() => Pilih(e.RowIndex));

    }



    private void MuatAwal()

    {

        cbProyek.DisplayMember = "nama_proyek";

        cbProyek.ValueMember = "id_proyek";

        cbProyek.DataSource = repo.SelectProyek();

        cbStatus.SelectedIndex = 0;

        MuatData();

    }



    private void MuatData()

    {

        dgv.DataSource = repo.Select();

        idTerpilih = 0;

    }



    private Developer BacaInput()

    {

        Developer d = cbStatus.Text == "freelance" ? new Freelance() : new FullTime();

        d.Nama = tbNama.Text;

        d.IdProyek = (int)cbProyek.SelectedValue!;

        if (!int.TryParse(tbFitur.Text, out int fitur) || !int.TryParse(tbBug.Text, out int bug))

            throw new ArgumentException("Fitur dan bug harus angka bulat");

        d.Fitur = fitur;

        d.Bug = bug;

        return d;

    }



    private void Tambah()

    {

        var d = BacaInput();

        if (!repo.CukupBudget(d)) { MessageBox.Show("Total gaji melebihi budget proyek"); return; }

        if (repo.Insert(d)) MessageBox.Show($"Data tersimpan. Skor: {d.HitungSkor():0.##}, Gaji: {d.HitungGaji():N0}");

        MuatData();

    }



    private void Ubah()

    {

        if (idTerpilih == 0) { MessageBox.Show("Pilih data dulu"); return; }

        var d = BacaInput();

        d.Id = idTerpilih;

        if (!repo.CukupBudget(d)) { MessageBox.Show("Total gaji melebihi budget proyek"); return; }

        if (repo.Update(d)) MessageBox.Show($"Data diubah. Skor: {d.HitungSkor():0.##}, Gaji: {d.HitungGaji():N0}");

        MuatData();

    }



    private void Hapus()

    {

        if (idTerpilih == 0) { MessageBox.Show("Pilih data dulu"); return; }

        if (MessageBox.Show("Hapus data ini?", "Konfirmasi",

                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        if (repo.Delete(idTerpilih)) MessageBox.Show("Data dihapus");

        MuatData();

    }



    private void Pilih(int baris)

    {

        if (baris < 0) return;

        var r = dgv.Rows[baris];

        idTerpilih = (int)r.Cells["id_dev"].Value;

        tbNama.Text = r.Cells["nama_dev"].Value.ToString();

        cbProyek.SelectedValue = r.Cells["id_proyek"].Value;

        cbStatus.Text = r.Cells["status_kontrak"].Value.ToString();

        tbFitur.Text = r.Cells["fitur_selesai"].Value.ToString();

        tbBug.Text = r.Cells["jumlah_bug"].Value.ToString();

    }



    private void Coba(Action aksi)

    {

        try { aksi(); }

        catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }

    }

}