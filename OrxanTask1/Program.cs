Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1
Console.Write("Adınızı daxil edin: ");
string ad = Console.ReadLine();

Console.Write("Yaşınızı daxil edin: ");
int yas = Convert.ToInt32(Console.ReadLine());

Console.Write("Boyunuzu daxil edin (məs: 1.80): ");
double boy = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Salam, mənim adım {ad}dır. Mən {yas} yaşım var, boyum {boy:F2} m-dir.");

// 2
const double Pi = 3.14159;

Console.Write("Dairənin radiusunu daxil edin: ");
double r = Convert.ToDouble(Console.ReadLine());

double sahe = Pi * r * r;

Console.WriteLine($"Dairənin sahəsi: {sahe}");

// 3
const double usdMezenne = 1.7;
const double eurMezenne = 1.82;

Console.Write("Manat (AZN) məbləğini daxil edin: ");
string daxilEdilen = Console.ReadLine();

if (double.TryParse(daxilEdilen, out double azn))
{
    double usd = azn / usdMezenne;
    double eur = azn / eurMezenne;

    Console.WriteLine($"Dollar (USD): {usd:F2}");
    Console.WriteLine($"Avro (EUR): {eur:F2}");
}
else
{
    Console.WriteLine("Səhv məlumat daxil etdiniz! Zəhmət olmasa yalnız rəqəm yazın.");
}

// 4
Console.Write("1-ci fənnin qiyməti: ");
string fenn1Str = Console.ReadLine();

Console.Write("2-ci fənnin qiyməti: ");
string fenn2Str = Console.ReadLine();

Console.Write("3-cü fənnin qiyməti: ");
string fenn3Str = Console.ReadLine();

Console.Write("4-cü fənnin qiyməti: ");
string fenn4Str = Console.ReadLine();

Console.Write("5-ci fənnin qiyməti: ");
string fenn5Str = Console.ReadLine();

int q1 = int.Parse(fenn1Str);
int q2 = int.Parse(fenn2Str);
int q3 = int.Parse(fenn3Str);
int q4 = int.Parse(fenn4Str);
int q5 = int.Parse(fenn5Str);

double ortaBal = (q1 + q2 + q3 + q4 + q5) / 5.0;

Console.WriteLine($"Sizin orta balınız: {ortaBal}");

if (ortaBal < 51)
{
    Console.WriteLine("Kəsildiniz");
}
else if (ortaBal >= 51 && ortaBal <= 90)
{
    Console.WriteLine("Orta nəticə");
}
else
{
    Console.WriteLine("Əla nəticə");
}

// 5
const double faiz = 0.12;

Console.Write("İlkin məbləği daxil edin: ");
double ilkinMebleg = Convert.ToDouble(Console.ReadLine());

Console.Write("Neçə il saxlayacaqsınız? ");
int ilSayi = Convert.ToInt32(Console.ReadLine());

double gelecekMebleg = ilkinMebleg * (1 + faiz * ilSayi);

Console.WriteLine($"{ilSayi} il sonra toplam məbləğ: {gelecekMebleg} AZN");

// 6
Console.Write("Qət edilən məsafəni daxil edin (km): ");
double mesafe = Convert.ToDouble(Console.ReadLine());

Console.Write("Sərf olunan yanacağı daxil edin (litr): ");
double yanacaq = Convert.ToDouble(Console.ReadLine());

if (mesafe <= 0 || yanacaq < 0)
{
    Console.WriteLine("Daxil edilən məlumat yanlışdır!");
}
else
{
    double serfiyyat = (yanacaq / mesafe) * 100;
    Console.WriteLine($"100 km üçün yanacaq sərfiyyatı: {serfiyyat:F2} litr");
}
