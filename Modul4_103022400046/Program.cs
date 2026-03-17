using System;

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

public class Program {
    public static void Main(string[] args) {
        string paket1 = "Basic";
        Console.WriteLine("Nama Paket: " + paket1 + " Kode Paket: " + KodePaket.getKodePaket(paket1));
    }
}