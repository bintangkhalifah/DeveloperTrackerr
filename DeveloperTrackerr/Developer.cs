public abstract class Developer

{

    public int Id { get; set; }

    public int IdProyek { get; set; }



    // ENCAPSULATION 

    private string nama = "";
    public string Nama

    {
        get => nama;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nama harus diisi");
            nama = value.Trim();
        }
    }

    private int fitur, bug;
    public int Fitur { get => fitur; set => fitur = NonNegatif(value); }
    public int Bug { get => bug; set => bug = NonNegatif(value); }
    private static int NonNegatif(int v) =>
        v >= 0 ? v : throw new ArgumentException("Angka tidak boleh negatif");



    // ABSTRACTION 

    public abstract string Status { get; }

    public abstract decimal HitungSkor();

    public abstract decimal HitungGaji();

}



// INHERITANCE (:)  dan  POLYMORPHISM (override) 

public class Freelance : Developer
{
    public override string Status => "freelance";
    public override decimal HitungSkor() =>

        Fitur == 0 ? 0 : 100m * (1 - (2m * Bug) / (3m * Fitur));
    public override decimal HitungGaji()

    {
        decimal skor = HitungSkor();
        decimal tarif = skor >= 80 ? 500_000 : skor >= 50 ? 400_000 : 250_000;
        return Fitur * tarif;
    }

}



public class FullTime : Developer

{

    public override string Status => "full time";



    public override decimal HitungSkor() => 10m * Fitur - 5m * Bug;



    public override decimal HitungGaji() =>

        Math.Max(0m, 5_000_000m + HitungSkor() * 20_000m);
}