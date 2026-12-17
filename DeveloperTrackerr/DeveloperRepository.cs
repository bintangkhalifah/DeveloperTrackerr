using System.Data;

using Npgsql;



public class DeveloperRepository

{

    private readonly string connString;

    public DeveloperRepository(string connString) => this.connString = connString;



    public DataTable Select() => Ambil("SELECT * FROM dev_select()");

    public DataTable SelectProyek() => Ambil("SELECT * FROM proyek_select()");



    public bool Insert(Developer d) => Jalankan(

        "SELECT dev_insert(@proyek, @nama, @status, @fitur, @bug, @gaji)", Isi(d)) == 1;



    public bool Update(Developer d)

    {

        var p = Isi(d);

        p.Add(new NpgsqlParameter("id", d.Id));

        return Jalankan(

            "SELECT dev_update(@id, @proyek, @nama, @status, @fitur, @bug, @gaji)", p) == 1;

    }



    public bool Delete(int id) => Jalankan(

        "SELECT dev_delete(@id)", new List<NpgsqlParameter> { new("id", id) }) == 1;



    // Total gaji di proyek (tanpa yang sedang diubah) + gaji baru <= budget 

    public bool CukupBudget(Developer d)

    {

        decimal budget = 0, total = d.HitungGaji();



        foreach (DataRow r in SelectProyek().Rows)

            if ((int)r["id_proyek"] == d.IdProyek) budget = (decimal)r["budget"];



        foreach (DataRow r in Select().Rows)

            if ((int)r["id_proyek"] == d.IdProyek && (int)r["id_dev"] != d.Id)

                total += (decimal)r["gaji"];



        return total <= budget;

    }



    private static List<NpgsqlParameter> Isi(Developer d) => new()

    {

        new("proyek", d.IdProyek),

        new("nama", d.Nama),

        new("status", d.Status),

        new("fitur", d.Fitur),

        new("bug", d.Bug),

        new("gaji", d.HitungGaji())

    };



    private DataTable Ambil(string sql)

    {

        using var conn = new NpgsqlConnection(connString);

        using var cmd = new NpgsqlCommand(sql, conn);

        conn.Open();

        using var reader = cmd.ExecuteReader();

        var dt = new DataTable();

        dt.Load(reader);

        return dt;

    }



    private int Jalankan(string sql, List<NpgsqlParameter> parameter)

    {

        using var conn = new NpgsqlConnection(connString);

        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddRange(parameter.ToArray());

        conn.Open();

        return (int)cmd.ExecuteScalar()!;

    }

}