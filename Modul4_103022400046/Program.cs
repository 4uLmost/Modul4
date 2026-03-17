using System;
//BAG1
public class KodePaket {
    public static string getKodePaket(string namaPaket) {
        string[] arrPaket = {
            "Basic", 
            "Standard", 
            "Premium",
            "Unilimited",
            "Gaming",
            "Streaming",
            "Family",
            "Business",
            "Student",
            "Traveler"
        };

        string[] arrKode = {
            "P201",
            "p202",
            "P203",
            "P204",
            "P205",
            "P206",
            "p207",
            "P208",
            "P209",
            "P210"
        };

        for (int i = 0; i < arrPaket.Length; i++) {
            if (arrPaket[i] == namaPaket) {
                return arrKode[i];
            }
        }
        return "Kode paket tidak ditemukan";
    }
}

//BAG2
public class MesinKopi
{
    public enum StateMesin
    {
        OFF, STANDBY, BREWING, MAINTENANCE
    }

    public enum TrigerMesin
    {
        POWER_ON, POWER_OFF, START_BREWING, FINISH_BREWING, START_MAINTENANCE, FINISH_MAINTENANCE
    }

    private StateMesin currentState;

    public MesinKopi()
    {
        currentState = StateMesin.OFF;
    }

    public void perintah(TrigerMesin triger)
    {
        if (currentState == StateMesin.OFF && triger == TrigerMesin.POWER_ON)
        {
            currentState = StateMesin.STANDBY;
            Console.WriteLine("Mesin Off berubah menjadi Standby");
        }
        else if (currentState == StateMesin.STANDBY && triger == TrigerMesin.START_BREWING)
        {
            currentState = StateMesin.BREWING;
            Console.WriteLine("Mesin Standby berubah menjadi Brewing");
        }
        else if (currentState == StateMesin.BREWING && triger == TrigerMesin.FINISH_BREWING)
        {
            currentState = StateMesin.STANDBY;
            Console.WriteLine("Mesin Brewing berubah menjadi Standby");
        }
        else if (currentState == StateMesin.STANDBY && triger == TrigerMesin.START_MAINTENANCE)
        {
            currentState = StateMesin.MAINTENANCE;
            Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
        }
        else if (currentState == StateMesin.MAINTENANCE && triger == TrigerMesin.FINISH_MAINTENANCE)
        {
            currentState = StateMesin.STANDBY;
            Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
        }
        else if (currentState == StateMesin.STANDBY && triger == TrigerMesin.POWER_OFF)
        {
            currentState = StateMesin.OFF;
            Console.WriteLine("Mesin Standby berubah menjadi Off");
        }
        else
        {
            Console.WriteLine("Perubahan State Tidak Valid");
        }
    }
}

//MAIN
public class Program {
    public static void Main(string[] args) {
        Console.WriteLine("=== Kode Paket ===");
        string paket1 = "Basic";
        string paket2 = "Premium";
        Console.WriteLine("Nama Paket: " + paket1 + " Kode Paket: " + KodePaket.getKodePaket(paket1));
        Console.WriteLine("Nama Paket: " + paket2 + " Kode Paket: " + KodePaket.getKodePaket(paket2));

        Console.WriteLine("\n=== Mesin Kopi ===");
        MesinKopi mesin = new MesinKopi();
        mesin.perintah(MesinKopi.TrigerMesin.POWER_ON);
        mesin.perintah(MesinKopi.TrigerMesin.START_BREWING);
        mesin.perintah(MesinKopi.TrigerMesin.FINISH_BREWING);
        mesin.perintah(MesinKopi.TrigerMesin.START_MAINTENANCE);
        mesin.perintah(MesinKopi.TrigerMesin.FINISH_MAINTENANCE);
        mesin.perintah(MesinKopi.TrigerMesin.POWER_OFF);
    }
}