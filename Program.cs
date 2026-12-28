using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqGyakorlo
{
    class Program
    {
        static void Main(string[] args)
        {
            // A feladatok leírását a Feladatlap.md fájlban találod.
            // Minden feladathoz tartozik egy Feladat##() metódus itt lent.
            // Írd meg a LINQ lekérdezést a metódus törzsében, majd
            // vedd ki a kommentet a hívása elől, hogy lásd az eredményt.

            Feladat01();
            Feladat02();
            Feladat03();
            Feladat04();
            Feladat05();
            Feladat06();
            Feladat07();
            Feladat08();
            Feladat09();
            Feladat10();
            Feladat11();
            Feladat12();
            Feladat13();
            Feladat14();
            Feladat15();
            Feladat16();
            Feladat17();
            Feladat18();
            Feladat19();
            Feladat20();
            Feladat21();
            Feladat22();
            Feladat23();
            Feladat24();
            Feladat25();
            Feladat26();
            Feladat27();
            Feladat28();
            Feladat29();
            Feladat30();
            Feladat31();
            Feladat32();
            Feladat33();
            Feladat34();
            Feladat35();
            Feladat36();
            Feladat37();
            Feladat38();
            Feladat39();
            Feladat40();
        }

        // ---------- 1. Szűrés — Where ----------

        // 1. Hallgatók, akiknek 4.0 fölötti az átlaga.
        static void Feladat01()
        {
            // Kiválasztjuk a 4,0 fölötti átlaggal rendelkező hallgatókat.
            var joTanulok = SampleData.Students
                .Where(hallgato => hallgato.GradeAverage > 4.0)
                .ToList();

            // Kiírjuk a megfelelő hallgatókat a konzolra.
            Console.WriteLine("4,0 fölötti átlagú hallgatók:");

            foreach (var hallgato in joTanulok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 2. Budapesti hallgatók.
        static void Feladat02()
        {
                // Kiválasztjuk azokat a hallgatókat, akik Budapesten laknak.
                var budapestiHallgatok = SampleData.Students
                    .Where(hallgato => hallgato.City == "Budapest")
                    .ToList();

                // Kiírjuk a budapesti hallgatók adatait.
                Console.WriteLine("Budapesti hallgatók:");

                foreach (var hallgato in budapestiHallgatok)
                {
                Console.WriteLine(hallgato);
                }
            Console.WriteLine("--------------------------------------------------");
        }

        // 3. Kurzusok, amelyek kreditértéke legalább 5.
        static void Feladat03()
        {
            // Kiválasztjuk a legalább 5 kredites kurzusokat.
            var magasKreditesKurzusok = SampleData.Courses
                .Where(kurzus => kurzus.Credit >= 5)
                .ToList();

            // Kiírjuk a megfelelő kurzusokat.
            Console.WriteLine("Legalább 5 kredites kurzusok:");

            foreach (var kurzus in magasKreditesKurzusok)
            {
                Console.WriteLine(kurzus);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 4. Hallgatók 20-23 év között (határokkal), akik nem budapestiek.
        static void Feladat04()
        {
            // Kiválasztjuk a 20–23 év közötti, nem budapesti hallgatókat.
            var megfeleloHallgatok = SampleData.Students
                .Where(hallgato =>
                    hallgato.Age >= 20 &&
                    hallgato.Age <= 23 &&
                    hallgato.City != "Budapest")
                .ToList();

            // Kiírjuk a feltételeknek megfelelő hallgatókat.
            Console.WriteLine("20–23 év közötti, nem budapesti hallgatók:");

            foreach (var hallgato in megfeleloHallgatok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 2. Vetítés — Select, SelectMany ----------

        // 5. Csak a hallgatók nevei.
        static void Feladat05()
        {
            // A hallgatók listájából csak a neveket választjuk ki.
            var hallgatoNevek = SampleData.Students
                .Select(hallgato => hallgato.Name)
                .ToList();

            // Kiírjuk a hallgatók neveit a konzolra.
            Console.WriteLine("Hallgatók nevei:");

            foreach (var nev in hallgatoNevek)
            {
                Console.WriteLine(nev);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 6. Anonim típusú lista: Name, GradeAverage.
        static void Feladat06()
        {
            // Minden hallgatóból kiválasztjuk a nevét és a tanulmányi átlagát.
            // A new kulcsszóval névtelen (anonim) objektumot hozunk létre.
            var hallgatoAtlagok = SampleData.Students
                .Select(hallgato => new
                {
                    hallgato.Name,
                    hallgato.GradeAverage
                })
                .ToList();

            // Kiírjuk a hallgatók nevét és tanulmányi átlagát.
            Console.WriteLine("Hallgatók és tanulmányi átlaguk:");

            foreach (var hallgato in hallgatoAtlagok)
            {
                Console.WriteLine($"{hallgato.Name}: {hallgato.GradeAverage:0.00}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 7. Kurzus neve + a kurzust tartó tanár neve (Select, Join nélkül).
        static void Feladat07()
        {
            // Végigmegyünk a kurzusokon, és minden kurzushoz
            // megkeressük a hozzá tartozó tanárt az azonosító alapján.
            var kurzusTanarok = SampleData.Courses
                .Select(kurzus => new
                {
                    KurzusNev = kurzus.Name,

                    // A kurzus TeacherId mezőjét összehasonlítjuk
                    // a tanár Id mezőjével.
                    TanarNev = SampleData.Teachers
                        .FirstOrDefault(tanar => tanar.Id == kurzus.TeacherId)?.Name
                })
                .ToList();

            // Kiírjuk a kurzusok és tanárok nevét.
            Console.WriteLine("Kurzusok és oktatóik:");

            foreach (var adat in kurzusTanarok)
            {
                Console.WriteLine($"{adat.KurzusNev} - {adat.TanarNev}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 8. SelectMany: beiratkozások lapos listája hallgató névvel.
        static void Feladat08()
        {
            // Minden hallgatóhoz megkeressük a hozzá tartozó beiratkozásokat.
            // A SelectMany az eredményeket egyetlen közös listába gyűjti.
            var beiratkozasok = SampleData.Students
                .SelectMany(hallgato => SampleData.Enrollments
                    .Where(beiratkozas => beiratkozas.StudentId == hallgato.Id)
                    .Select(beiratkozas => new
                    {
                        StudentName = hallgato.Name,
                        CourseId = beiratkozas.CourseId,
                        Grade = beiratkozas.Grade
                    }))
                .ToList();

            // Kiírjuk az összes beiratkozást.
            Console.WriteLine("Hallgatók beiratkozásai:");

            foreach (var beiratkozas in beiratkozasok)
            {
                Console.WriteLine(
                    $"{beiratkozas.StudentName} - " +
                    $"Kurzus ID: {beiratkozas.CourseId}, " +
                    $"Jegy: {beiratkozas.Grade}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 3. Rendezés — OrderBy, ThenBy, Reverse ----------

        // 9. Hallgatók átlag szerint csökkenő sorrendben.
        static void Feladat09()
        {
            // A hallgatókat tanulmányi átlag szerint csökkenő sorrendbe rendezzük.
            var rendezettHallgatok = SampleData.Students
                .OrderByDescending(hallgato => hallgato.GradeAverage)
                .ToList();

            // Kiírjuk a rendezett hallgatók adatait.
            Console.WriteLine("Hallgatók tanulmányi átlag szerint, csökkenő sorrendben:");

            foreach (var hallgato in rendezettHallgatok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 10. Hallgatók város szerint, majd név szerint növekvő sorrendben.
        static void Feladat10()
        {
            // Először város, majd név szerint rendezzük a hallgatókat.
            var rendezettHallgatok = SampleData.Students
                .OrderBy(hallgato => hallgato.City)
                .ThenBy(hallgato => hallgato.Name)
                .ToList();

            // Kiírjuk a rendezett hallgatókat.
            Console.WriteLine("Hallgatók város és név szerint rendezve:");

            foreach (var hallgato in rendezettHallgatok)
            {
                Console.WriteLine($"{hallgato.City} - {hallgato.Name}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 11. Kurzusok eredeti sorrendjének megfordítása (Reverse).
        static void Feladat11()
        {
            // Megfordítjuk a kurzusok eredeti sorrendjét.
            var forditottKurzusok = SampleData.Courses
                .AsEnumerable()
                .Reverse()
                .ToList();

            // Kiírjuk a kurzusokat fordított sorrendben.
            Console.WriteLine("Kurzusok fordított sorrendben:");

            foreach (var kurzus in forditottKurzusok)
            {
                Console.WriteLine(kurzus.Name);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 4. Csoportosítás — GroupBy ----------

        // 12. Hallgatók száma városonként.
        static void Feladat12()
        {
            // A hallgatókat lakóhelyük szerint csoportosítjuk.
            var varosok = SampleData.Students
                .GroupBy(hallgato => hallgato.City)
                .ToList();

            // Kiírjuk az egyes városokat és a hozzájuk tartozó hallgatók számát.
            Console.WriteLine("Hallgatók száma városonként:");

            foreach (var varos in varosok)
            {
                Console.WriteLine($"{varos.Key}: {varos.Count()} fő");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 13. Átlagos tanulmányi átlag városonként.
        static void Feladat13()
        {
            // A hallgatókat város szerint csoportosítjuk.
            var varosok = SampleData.Students
                .GroupBy(hallgato => hallgato.City)
                .ToList();

            // Minden városban kiszámítjuk a hallgatók átlagát.
            Console.WriteLine("Tanulmányi átlag városonként:");

            foreach (var varos in varosok)
            {
                double tanulmanyiAtlag = varos.Average(hallgato => hallgato.GradeAverage);

                Console.WriteLine($"{varos.Key}: {tanulmanyiAtlag:0.00}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 14. Kurzusnevek kategóriánként.
        static void Feladat14()
        {
            // A kurzusokat kategóriák szerint csoportosítjuk.
            var kategoriak = SampleData.Courses
                .GroupBy(kurzus => kurzus.Category)
                .ToList();

            // Kiírjuk a kategóriákat és a hozzájuk tartozó kurzusokat.
            Console.WriteLine("Kurzusok kategóriánként:");

            foreach (var kategoria in kategoriak)
            {
                Console.WriteLine($"\n{kategoria.Key}:");

                foreach (var kurzus in kategoria)
                {
                    Console.WriteLine($"- {kurzus.Name}");
                }
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 5. Összekapcsolás — Join, GroupJoin ----------

        // 15. Enrollments + Students Join: hallgató neve minden beiratkozáshoz.
        static void Feladat15()
        {
            // A beiratkozásokat összekapcsoljuk a hallgatókkal.
            var beiratkozasok = SampleData.Enrollments
                .Join(
                    SampleData.Students,
                    beiratkozas => beiratkozas.StudentId,
                    hallgato => hallgato.Id,
                    (beiratkozas, hallgato) => new
                    {
                        HallgatoNev = hallgato.Name,
                        KurzusId = beiratkozas.CourseId,
                        Jegy = beiratkozas.Grade
                    })
                .ToList();

            // Kiírjuk a beiratkozásokat a hallgatók nevével.
            Console.WriteLine("Beiratkozások hallgatói nevekkel:");

            foreach (var adat in beiratkozasok)
            {
                Console.WriteLine(
                    $"{adat.HallgatoNev} - Kurzus ID: {adat.KurzusId}, Jegy: {adat.Jegy}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 16. Háromtáblás Join: hallgató neve, kurzus neve, érdemjegy.
        static void Feladat16()
        {
            // Először a beiratkozásokat összekapcsoljuk a hallgatókkal.
            var eredmenyek = SampleData.Enrollments
                .Join(
                    SampleData.Students,
                    beiratkozas => beiratkozas.StudentId,
                    hallgato => hallgato.Id,
                    (beiratkozas, hallgato) => new
                    {
                        Beiratkozas = beiratkozas,
                        HallgatoNev = hallgato.Name
                    })

                // Ezután az eredményt összekapcsoljuk a kurzusokkal.
                .Join(
                    SampleData.Courses,
                    adat => adat.Beiratkozas.CourseId,
                    kurzus => kurzus.Id,
                    (adat, kurzus) => new
                    {
                        HallgatoNev = adat.HallgatoNev,
                        KurzusNev = kurzus.Name,
                        Jegy = adat.Beiratkozas.Grade
                    })
                .ToList();

            // Kiírjuk a hallgatók kurzusait és jegyeit.
            Console.WriteLine("Hallgatók, kurzusok és jegyek:");

            foreach (var adat in eredmenyek)
            {
                Console.WriteLine(
                    $"{adat.HallgatoNev} - {adat.KurzusNev} - Jegy: {adat.Jegy}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 17. GroupJoin: hallgatónként a beiratkozásai (azok is, akiknek nincs).
        static void Feladat17()
        {
            // Minden hallgatóhoz hozzárendeljük a beiratkozásait.
            var hallgatoBeiratkozasok = SampleData.Students
                .GroupJoin(
                    SampleData.Enrollments,
                    hallgato => hallgato.Id,
                    beiratkozas => beiratkozas.StudentId,
                    (hallgato, beiratkozasok) => new
                    {
                        HallgatoNev = hallgato.Name,
                        Beiratkozasok = beiratkozasok.ToList()
                    })
                .ToList();

            // Kiírjuk az összes hallgatót és a beiratkozásait.
            Console.WriteLine("Hallgatók és beiratkozásaik:");

            foreach (var hallgato in hallgatoBeiratkozasok)
            {
                Console.WriteLine($"\n{hallgato.HallgatoNev}:");

                // Ellenőrizzük, hogy van-e beiratkozása.
                if (hallgato.Beiratkozasok.Count == 0)
                {
                    Console.WriteLine("Nincs beiratkozása.");
                }
                else
                {
                    foreach (var beiratkozas in hallgato.Beiratkozasok)
                    {
                        Console.WriteLine(
                            $"- Kurzus ID: {beiratkozas.CourseId}, Jegy: {beiratkozas.Grade}");
                    }
                }
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 6. Halmazműveletek — Distinct, Union, Intersect, Except, Concat, Zip ----------

        // 18. Hány különböző város van a hallgatók között (Distinct).
        static void Feladat18()
        {
            // Lekérjük a hallgatók városait, az ismétlődéseket eltávolítjuk.
            var varosok = SampleData.Students
                .Select(hallgato => hallgato.City)
                .Distinct()
                .ToList();

            Console.WriteLine("Különböző városok:");

            foreach (var varos in varosok)
            {
                Console.WriteLine(varos);
            }

            // Megszámoljuk a különböző városokat.
            Console.WriteLine($"Városok száma: {varosok.Count}");
            Console.WriteLine("--------------------------------------------------");
        }

        // 19. Különböző kurzuskategóriák (Distinct).
        static void Feladat19()
        {
            // Kiválasztjuk a kurzusok kategóriáit,
            // majd eltávolítjuk az ismétlődéseket.
            var kategoriak = SampleData.Courses
                .Select(kurzus => kurzus.Category)
                .Distinct()
                .ToList();

            Console.WriteLine("Különböző kurzuskategóriák:");

            foreach (var kategoria in kategoriak)
            {
                Console.WriteLine(kategoria);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 20. Union, Intersect, Except a "kiváló" (átlag >= 4.5) és "budapesti" hallgatók nevei között.
        static void Feladat20()
        {
            // Legalább 4,5-ös átlagú hallgatók nevei.
            var joTanulok = SampleData.Students
                .Where(hallgato => hallgato.GradeAverage >= 4.5)
                .Select(hallgato => hallgato.Name)
                .ToList();

            // Budapesti hallgatók nevei.
            var budapestiek = SampleData.Students
                .Where(hallgato => hallgato.City == "Budapest")
                .Select(hallgato => hallgato.Name)
                .ToList();

            // Egyesítés: akik bármelyik listában szerepelnek.
            var egyesites = joTanulok.Union(budapestiek).ToList();

            // Metszet: akik mindkét listában szerepelnek.
            var metszet = joTanulok.Intersect(budapestiek).ToList();

            // Különbség: jó tanulók, akik nem budapestiek.
            var kulonbseg = joTanulok.Except(budapestiek).ToList();

            Console.WriteLine("Egyesítés (Union):");

            foreach (var nev in egyesites)
            {
                Console.WriteLine(nev);
            }

            Console.WriteLine("\nMetszet (Intersect):");

            foreach (var nev in metszet)
            {
                Console.WriteLine(nev);
            }

            Console.WriteLine("\nKülönbség (Except):");

            foreach (var nev in kulonbseg)
            {
                Console.WriteLine(nev);
            }
            Console.WriteLine("--------------------------------------------------");

        }

        // 21. Concat: Matematika + Informatika kurzusnevek.
        static void Feladat21()
        {
            // Matematikai kurzusok nevei.
            var matematikaKurzusok = SampleData.Courses
                .Where(kurzus => kurzus.Category == "Matematika")
                .Select(kurzus => kurzus.Name)
                .ToList();

            // Informatikai kurzusok nevei.
            var informatikaKurzusok = SampleData.Courses
                .Where(kurzus => kurzus.Category == "Informatika")
                .Select(kurzus => kurzus.Name)
                .ToList();

            // A két listát egymás után összefűzzük.
            var osszesKurzus = matematikaKurzusok
                .Concat(informatikaKurzusok)
                .ToList();

            Console.WriteLine("Matematika és informatika kurzusok:");

            foreach (var kurzus in osszesKurzus)
            {
                Console.WriteLine(kurzus);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 22. Zip: első 4 hallgató neve + első 4 kurzus neve párban.
        static void Feladat22()
        {
            // Lekérjük az első négy hallgató nevét.
            var hallgatoNevek = SampleData.Students
                .Select(hallgato => hallgato.Name)
                .Take(4)
                .ToList();

            // Lekérjük az első négy kurzus nevét.
            var kurzusNevek = SampleData.Courses
                .Select(kurzus => kurzus.Name)
                .Take(4)
                .ToList();

            // A két listát az elemek sorrendje alapján párosítjuk.
            var parok = hallgatoNevek
                .Zip(kurzusNevek, (hallgato, kurzus) => new
                {
                    HallgatoNev = hallgato,
                    KurzusNev = kurzus
                })
                .ToList();

            Console.WriteLine("Hallgatók és kurzusok párosítása:");

            foreach (var par in parok)
            {
                Console.WriteLine($"{par.HallgatoNev} - {par.KurzusNev}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 7. Aggregálás — Count, Sum, Average, Min, Max, Aggregate ----------

        // 23. Hallgatók száma összesen, illetve akiknek átlaga > 4.0 (Count).
        static void Feladat23()
        {
            // Megszámoljuk az összes hallgatót.
            int osszesHallgato = SampleData.Students.Count();

            // Megszámoljuk a 4,0 fölötti átlagú hallgatókat.
            int joTanulok = SampleData.Students
                .Count(hallgato => hallgato.GradeAverage > 4.0);

            Console.WriteLine($"Összes hallgató: {osszesHallgato} fő");
            Console.WriteLine($"4,0 fölötti átlagú hallgatók: {joTanulok} fő");
            Console.WriteLine("--------------------------------------------------");
        }

        // 24. Az összes kurzus kredit-összege (Sum).
        static void Feladat24()
        {
            // Összeadjuk az összes kurzus kreditértékét.
            int osszesKredit = SampleData.Courses
                .Sum(kurzus => kurzus.Credit);

            Console.WriteLine($"Összes kredit: {osszesKredit}");
            Console.WriteLine("--------------------------------------------------");
        }

        // 25. Hallgatók átlagéletkora (Average).
        static void Feladat25()
        {
            // Kiszámítjuk a hallgatók életkorának átlagát.
            double atlagEletkor = SampleData.Students
                .Average(hallgato => hallgato.Age);

            Console.WriteLine($"A hallgatók átlagéletkora: {atlagEletkor:0.00} év");
            Console.WriteLine("--------------------------------------------------");
        }

        // 26. Legfiatalabb és legidősebb hallgató életkora (Min, Max).
        static void Feladat26()
        {
            // Megkeressük a legkisebb életkort.
            int legfiatalabb = SampleData.Students
                .Min(hallgato => hallgato.Age);

            // Megkeressük a legnagyobb életkort.
            int legidosebb = SampleData.Students
                .Max(hallgato => hallgato.Age);

            Console.WriteLine($"Legfiatalabb hallgató életkora: {legfiatalabb} év");
            Console.WriteLine($"Legidősebb hallgató életkora: {legidosebb} év");
            Console.WriteLine("--------------------------------------------------");
        }

        // 27. Aggregate: hallgatónevek vesszővel elválasztva egy stringbe.
        static void Feladat27()
        {
            // Lekérjük a hallgatók neveit.
            var hallgatoNevek = SampleData.Students
                .Select(hallgato => hallgato.Name);

            // A neveket egyetlen szöveggé fűzzük össze.
            string osszefuzottNevek = hallgatoNevek
                .Aggregate((eddigiSzoveg, kovetkezoNev) =>
                    eddigiSzoveg + ", " + kovetkezoNev);

            Console.WriteLine("Hallgatók nevei:");
            Console.WriteLine(osszefuzottNevek);
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 8. Elemkiválasztás — First, Last, Single, ElementAt ----------

        // 28. Első szegedi hallgató (First/FirstOrDefault).
        static void Feladat28()
        {
            // Megkeressük az első szegedi hallgatót.
            var elsoSzegedi = SampleData.Students
                .First(hallgato => hallgato.City == "Szeged");

            Console.WriteLine("Első szegedi hallgató (First):");
            Console.WriteLine(elsoSzegedi);

            // Ugyanezt megkeressük a FirstOrDefault segítségével.
            var szegediHallgato = SampleData.Students
                .FirstOrDefault(hallgato => hallgato.City == "Szeged");

            Console.WriteLine("\nElső szegedi hallgató (FirstOrDefault):");

            if (szegediHallgato != null)
            {
                Console.WriteLine(szegediHallgato);
            }
            else
            {
                Console.WriteLine("Nem található szegedi hallgató.");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 29. Az egyetlen "Lakatos Kata" nevű hallgató (Single/SingleOrDefault),
        //     majd egy olyan eset kipróbálása try-catch-csel, ahol több találat van.
        static void Feladat29()
        {
            // Megkeressük Lakatos Katát.
            var hallgato = SampleData.Students
                .Single(hallgato => hallgato.Name == "Lakatos Kata");

            Console.WriteLine("Keresett hallgató:");
            Console.WriteLine(hallgato);

            // Szándékosan több találatot eredményező keresés.
            try
            {
                var budapestiHallgato = SampleData.Students
                    .Single(hallgato => hallgato.City == "Budapest");

                Console.WriteLine(budapestiHallgato);
            }
            catch (InvalidOperationException)
            {
                // A Single hibát dob, ha nem pontosan egy találat van.
                Console.WriteLine("Hiba: több budapesti hallgató is található!");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 30. A 3. indexű (0-tól) hallgató (ElementAt).
        static void Feladat30()
        {
            // Lekérjük a hallgatók listájának 3-as indexű elemét.
            var hallgato = SampleData.Students
                .ElementAt(3);

            Console.WriteLine("A 3-as indexű hallgató:");
            Console.WriteLine(hallgato);
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 9. Particionálás — Skip, Take, SkipWhile, TakeWhile, Chunk ----------

        // 31. TOP 3 hallgató átlag szerint (Take).
        static void Feladat31()
        {
            // A hallgatókat átlag szerint csökkenő sorrendbe rendezzük,
            // majd kiválasztjuk az első három hallgatót.
            var legjobbHallgatok = SampleData.Students
                .OrderByDescending(hallgato => hallgato.GradeAverage)
                .Take(3)
                .ToList();

            Console.WriteLine("A három legjobb hallgató:");

            foreach (var hallgato in legjobbHallgatok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 32. Az első 3 utáni hallgatók (Skip).
        static void Feladat32()
        {
            // A hallgatókat átlag szerint csökkenő sorrendbe rendezzük,
            // majd kihagyjuk az első három hallgatót.
            var tovabbiHallgatok = SampleData.Students
                .OrderByDescending(hallgato => hallgato.GradeAverage)
                .Skip(3)
                .ToList();

            Console.WriteLine("A három legjobb hallgató utáni hallgatók:");

            foreach (var hallgato in tovabbiHallgatok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 33. Életkor szerint rendezve: TakeWhile (21 évnél fiatalabbak), majd SkipWhile (a többi).
        static void Feladat33()
        {
            // A hallgatókat életkor szerint növekvő sorrendbe rendezzük.
            var rendezettHallgatok = SampleData.Students
                .OrderBy(hallgato => hallgato.Age)
                .ToList();

            // Kiválasztjuk a lista elejéről a 21 évnél fiatalabbakat.
            var fiatalabbHallgatok = rendezettHallgatok
                .TakeWhile(hallgato => hallgato.Age < 21)
                .ToList();

            // Átugorjuk a lista elején lévő 21 évnél fiatalabbakat.
            var idosebbHallgatok = rendezettHallgatok
                .SkipWhile(hallgato => hallgato.Age < 21)
                .ToList();

            Console.WriteLine("21 évnél fiatalabb hallgatók:");

            foreach (var hallgato in fiatalabbHallgatok)
            {
                Console.WriteLine(hallgato);
            }

            Console.WriteLine("\n21 éves vagy idősebb hallgatók:");

            foreach (var hallgato in idosebbHallgatok)
            {
                Console.WriteLine(hallgato);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 34. Hallgatók felbontása 4 fős csoportokra (Chunk).
        static void Feladat34()
        {
            // A hallgatókat négyes csoportokra bontjuk.
            var hallgatoCsoportok = SampleData.Students
                .Chunk(4)
                .ToList();

            Console.WriteLine("Hallgatók négyes csoportokban:");

            int csoportSzam = 1;

            // Végigmegyünk a létrehozott csoportokon.
            foreach (var csoport in hallgatoCsoportok)
            {
                Console.WriteLine($"\n{csoportSzam}. csoport:");

                // Kiírjuk az adott csoport hallgatóit.
                foreach (var hallgato in csoport)
                {
                    Console.WriteLine(hallgato.Name);
                }

                csoportSzam++;
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // ---------- 10. Egyéb — Any, All, Contains, ToDictionary, ToHashSet, DefaultIfEmpty ----------

        // 35. Van-e hallgató 2.5 alatti átlaggal (Any).
        static void Feladat35()
        {
            // Megvizsgáljuk, van-e 2,5 alatti átlagú hallgató.
            bool vanGyengeAtlag = SampleData.Students
                .Any(hallgato => hallgato.GradeAverage < 2.5);

            Console.WriteLine($"Van 2,5 alatti átlagú hallgató? {vanGyengeAtlag}");
            Console.WriteLine("--------------------------------------------------");
        }

        // 36. Minden hallgató 18 évesnél idősebb-e (All).
        static void Feladat36()
        {
            // Ellenőrizzük, hogy minden hallgató 18 évnél idősebb-e.
            bool mindenkiFelnot = SampleData.Students
                .All(hallgato => hallgato.Age > 18);

            Console.WriteLine($"Minden hallgató elmúlt 18 éves? {mindenkiFelnot}");
            Console.WriteLine("--------------------------------------------------");
        }

        // 37. Szerepel-e "Pécs" a városok között (Contains).
        static void Feladat37()
        {
            // Lekérjük a hallgatók városait.
            var varosok = SampleData.Students
                .Select(hallgato => hallgato.City)
                .ToList();

            // Megvizsgáljuk, hogy szerepel-e Pécs a listában.
            bool vanPecs = varosok.Contains("Pécs");

            Console.WriteLine($"Szerepel Pécs a városok között? {vanPecs}");
            Console.WriteLine("--------------------------------------------------");
        }

        // 38. Dictionary<int, string> a hallgatók Id-je és neve alapján (ToDictionary).
        static void Feladat38()
        {
            // Szótárat készítünk: kulcs = hallgató ID, érték = hallgató neve.
            Dictionary<int, string> hallgatoSzotar = SampleData.Students
                .ToDictionary(
                    hallgato => hallgato.Id,
                    hallgato => hallgato.Name
                );

            Console.WriteLine("Hallgatók szótárban:");

            foreach (var hallgato in hallgatoSzotar)
            {
                Console.WriteLine($"{hallgato.Key}: {hallgato.Value}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 39. HashSet<string> a kurzuskategóriákból (ToHashSet).
        static void Feladat39()
        {
            // A kurzuskategóriákat egyedi értékeket tároló halmazba gyűjtjük.
            HashSet<string> kategoriak = SampleData.Courses
                .Select(kurzus => kurzus.Category)
                .ToHashSet();

            Console.WriteLine("Egyedi kurzuskategóriák:");

            foreach (var kategoria in kategoriak)
            {
                Console.WriteLine(kategoria);
            }
            Console.WriteLine("--------------------------------------------------");
        }

        // 40. Nem létező kurzushoz tartozó beiratkozások, DefaultIfEmpty kezeléssel.
        static void Feladat40()
        {
            // Nem létező kurzus beiratkozásait keressük.
            var beiratkozasok = SampleData.Enrollments
                .Where(beiratkozas => beiratkozas.CourseId == 999)
                .Select(beiratkozas => $"Hallgató ID: {beiratkozas.StudentId}")
                .DefaultIfEmpty("Nincs beiratkozás ehhez a kurzushoz.")
                .ToList();

            Console.WriteLine("A 999-es kurzus beiratkozásai:");

            foreach (var beiratkozas in beiratkozasok)
            {
                Console.WriteLine(beiratkozas);
            }
        }
    }
}
