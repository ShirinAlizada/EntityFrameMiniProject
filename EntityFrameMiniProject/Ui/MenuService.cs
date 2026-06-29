using EntityFrameMiniProject.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameMiniProject.Ui
{
    internal class MenuService
    {
        // Şöbə və İşçi əməliyyatlarını bazada icra etmək üçün servis dəyişənləri (bununla verilənlər bazasına qoşuluruq)
        private readonly DepartmentServices _departmentService;
        private readonly EmployeeServices _employeeService;

        // Constructor: MenuService sinfi yaranan kimi servislərin instansiyasını (obyektini) yaradır
        public MenuService()
        {
            // Biznes servislərimizi UI-a tanıtdırırıq
            _departmentService = new DepartmentServices();
            _employeeService = new EmployeeServices();
        }

        // Proqramın əsas işləmə mexanizmi. Menyunun sonsuz dövrlə ekranda qalmasını təmin edir
        public void Run()
        {
            // Proqramın davam edib-etməyəcəyini yoxlayan flag (bayraq)
            bool isRunning = true;

            // İstifadəçi '0' seçənə qədər bu dövr sonsuz olaraq təkrarlanır
            while (isRunning)
            {
                // Hər dövrün başında ekran təmizlənir ki, köhnə yazılar alt-alta yığılmasın
                Console.Clear();
                Console.WriteLine("--- MENU ---");
                Console.WriteLine("1) Yeni şöbe elave et");
                Console.WriteLine("2) Yeni işçi elave et");
                Console.WriteLine("3) Bütün şöbeleri göster");
                Console.WriteLine("4) Bütün işçileri göster");
                Console.WriteLine("5) İşçini yenile (Maaş/Şöbe)"); // YENİ
                Console.WriteLine("6) İşçini sil"); // YENİ
                Console.WriteLine("7) Statistika ve Hesabatlar"); // YENİ
                Console.WriteLine("8) İşçi axtar (Ad/Soyad üzre)"); // YENİ
                Console.WriteLine("9) Şöbeye göre işçileri filtrle"); // YENİ
                Console.WriteLine("0) Çıxış");
                Console.Write("Seçiminiz: ");

                // İstifadəçinin daxil etdiyi menyu rəqəmi oxunur
                string choice = Console.ReadLine();

                // Daxil edilən rəqəmə uyğun metoda yönləndirmə (routing) edilir
                switch (choice)
                {
                    case "1":
                        CreateDepartmentUI(); // Şöbə yaratma ekranına keçid
                        break;
                    case "2":
                        CreateEmployeeUI(); // İşçi yaratma ekranına keçid
                        break;
                    case "3":
                        DisplayDepartmentsUI(); // Şöbələri listələmə ekranına keçid
                        break;
                    case "4":
                        DisplayEmployeesUI(); // İşçiləri listələmə ekranına keçid
                        break;
                    case "5":
                        UpdateEmployeeUI(); // İşçi məlumatlarını yeniləmə ekranına keçid
                        break;
                    case "6":
                        DeleteEmployeeUI(); // İşçi silmə ekranına keçid
                        break;
                    case "7":
                        ShowStatisticsUI(); // Statistika hesablama ekranına keçid
                        break;
                    case "8": // YENİ
                        SearchEmployeeUI(); // Ad/Soyad axtarış ekranına keçid
                        break;
                    case "9": // YENİ
                        FilterEmployeeByDepartmentUI(); // Şöbəyə görə süzgəc (filtr) ekranına keçid
                        break;
                    case "0":
                        isRunning = false; // Dövrü dayandırır, beləcə proqram bağlanır
                        Console.WriteLine("Proqramdan çıxılır...");
                        break;
                    default:
                        // Siyahıdan kənar (məsələn '55') nəsə yazılarsa verilən xəta mesajı
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }

        // 1. YENİ ŞÖBƏ ƏLAVƏ ET (Dövrlü və Təhlükəsiz Variant)
        private void CreateDepartmentUI()
        {
            // İstifadəçi düzgün ad yazana və ya '0' ilə çıxana qədər dövr davam edir
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== YENİ ŞÖBE ELAVE ET ('0' - Menyuya Qayıt) ===");
                Console.Write("Şöbe adı: ");

                // Trim() metodu yazının əvvəlində və sonundakı lazımsız boşluqları silir
                string deptName = Console.ReadLine()?.Trim();

                // Yalnız '0' yazılarsa əsas menyuya qayıdır
                if (deptName == "0") return;

                // 1. Boşluq yoxlanışı: İstifadəçi heç nə yazmadan Enter sıxıbsa xəta verir
                if (string.IsNullOrWhiteSpace(deptName))
                {
                    Console.WriteLine("\nXeta: Şöbe adı boş ola bilmez!");
                    Console.ReadLine(); // Mesajı oxumaq üçün ekranı dondurur
                    continue; // Dövrün başına qaytarır, yenidən ad istəyir
                }

                // 2. Uzunluq yoxlanışı (Məsələn, ən az 3 simvol olmalıdır)
                if (deptName.Length < 3)
                {
                    Console.WriteLine("\nXeta: Şöbe adı çox qısadır (En az 3 simvol olmalıdır)!");
                    Console.ReadLine();
                    continue; // Dövrün başına qaytarır
                }

                // 3. Rəqəm yoxlanışı (Sırf rəqəmlərdən və ya mənfi ədədlərdən ibarətdirsə rədd et)
                // double.TryParse mətni rəqəmə çevirə bilirsə true qaytarır (yəni istifadəçi söz yox, rəqəm yazıb)
                if (double.TryParse(deptName, out _))
                {
                    Console.WriteLine("\nXeta: Şöbe adı sırf reqemlerden ibaret ola bilmez!");
                    Console.ReadLine();
                    continue; // Dövrün başına qaytarır
                }

                // Bütün yoxlanışlardan keçdisə bazaya yazırıq
                _departmentService.Add(deptName);
                Console.WriteLine("\nŞöbe uğurla elave olundu!");
                System.Threading.Thread.Sleep(1000); // 1 saniyə gözlədir ki, istifadəçi uğur mesajını görsün
            }
        }

        // 2. YENİ İŞÇİ ƏLAVƏ ET (Dövrlü və Təhlükəsiz Variant)
        private void CreateEmployeeUI()
        {
            while (true) // ƏSAS XARİCİ DÖVR
            {
                // Bazadakı mövcud şöbələri gətiririk
                var depts = _departmentService.GetAll();

                // Əgər bazada heç bir şöbə yoxdursa, işçi yaratmağa icazə verilmir (çünki işçi şöbəsiz ola bilməz)
                if (depts.Count == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Evvelce ən azı bir şöbe yaratmalısınız!");
                    Console.ReadLine();
                    return; // Metoddan tamamilə çıxır və əsas menyuya qayıdır
                }

                // İşçi məlumatlarını müvəqqəti saxlamaq üçün dəyişənlər initialized olunur
                string empName = "";
                string empSurname = "";
                decimal empSalary = 0;
                int selectedDeptId = 0;

                // 1. Ad yoxlanışı (TƏHLÜKƏSİZ)
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== YENİ İŞÇİ ELAVE ET ('0' - Menyuya Qayıt) ===");
                    Console.Write("İşçinin adı: ");
                    empName = Console.ReadLine()?.Trim();
                    if (empName == "0") return; // Menyuya qayıt

                    // Ad boş qoyula bilməz
                    if (string.IsNullOrWhiteSpace(empName))
                    {
                        Console.WriteLine("\nXeta: Ad boş ola bilmez!");
                        Console.ReadLine();
                        continue;
                    }

                    // Ad minimum 3 hərfdən ibarət olmalıdır
                    if (empName.Length < 3)
                    {
                        Console.WriteLine("\nXeta: Ad çox qısadır (En azı 3 herf olmalıdır)!");
                        Console.ReadLine();
                        continue;
                    }

                    // Ad yerinə sırf rəqəm yazılıbsa xəta verir
                    if (double.TryParse(empName, out _))
                    {
                        Console.WriteLine("\nXeta: Ad sırf reqemlerden ibaret ola bilmez!");
                        Console.ReadLine();
                        continue;
                    }

                    break; // Hər şey düzgündürsə daxili ad dövründən çıx və soyada keç
                }

                // 2. Soyad yoxlanışı (TƏHLÜKƏSİZ)
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== YENİ İŞÇİ ELAVE ET ('0' - Menyuya Qayıt) ===");
                    Console.WriteLine($"Adı: {empName}"); // İstifadəçinin bir addım öncə yazdığı adı yuxarıda göstərir
                    Console.Write("İşçinin soyadı: ");
                    empSurname = Console.ReadLine()?.Trim();
                    if (empSurname == "0") return;

                    // Soyad boş qoyula bilməz
                    if (string.IsNullOrWhiteSpace(empSurname))
                    {
                        Console.WriteLine("\nXeta: Soyad boş ola bilmez!");
                        Console.ReadLine();
                        continue;
                    }

                    // Soyad minimum 3 hərfdən ibarət olmalıdır
                    if (empSurname.Length < 3)
                    {
                        Console.WriteLine("\nXeta: Soyad çox qısadır (En azı 3 herf olmalıdır)!");
                        Console.ReadLine();
                        continue;
                    }

                    // Soyad yerinə rəqəm yazılıbsa imtina edir
                    if (double.TryParse(empSurname, out _))
                    {
                        Console.WriteLine("\nXeta: Soyad sırf reqemlerden ibaret ola bilmez!");
                        Console.ReadLine();
                        continue;
                    }

                    break; // Soyad düzgündürsə, daxili soyad dövründən çıxır
                }

                // 3. Maaş yoxlanışı (Mövcud kodun onsuz da yaxşı idi, saxladıq)
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== YENİ İŞÇİ ELAVE ET ('0' - Menyuya Qayıt) ===");
                    Console.WriteLine($"Adı: {empName} | Soyadı: {empSurname}");
                    Console.Write("Maaşı (AZN): ");
                    string salaryStr = Console.ReadLine()?.Trim();
                    if (salaryStr == "0") return;

                    // Mətni decimal-a çevirə bilirsə və maaş sıfırdan böyükdürsə qəbul edir
                    if (decimal.TryParse(salaryStr, out empSalary) && empSalary > 0) break;

                    // Əks halda xəta mesajı verir və dövr təkrarlanır
                    Console.WriteLine("\nXeta: Maaş menfi, sıfır ve ya herf ola bilmez.");
                    Console.ReadLine();
                }

                // 4. Şöbə ID yoxlanışı (Mövcud kodun düzgün işləyirdi, saxladıq)
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== YENİ İŞÇİ ELAVE ET ('0' - Menyuya Qayıt) ===");
                    Console.WriteLine($"Adı: {empName} | Soyadı: {empSurname} | Maaş: {empSalary} AZN\n");

                    // Mövcud olan şöbələrin siyahısını və ID-lərini ekrana çıxarır ki, istifadəçi seçim edə bilsin
                    Console.WriteLine("Mövcud Şöbeler:");
                    foreach (var d in depts)
                    {
                        Console.WriteLine($"  ID: {d.Id} | Şöbe: {d.Name}");
                    }

                    Console.Write("\nŞöbe ID-sini seçin: ");
                    string idStr = Console.ReadLine()?.Trim();
                    if (idStr == "0") return;

                    // Daxil edilən ID rəqəmdirsə və bazadan gələn şöbə siyahısında (Any) belə bir ID varsa dövrdən çıxır
                    if (int.TryParse(idStr, out selectedDeptId) && depts.Any(x => x.Id == selectedDeptId)) break;

                    // Siyahıda olmayan yanlış bir ID yazılıbsa xəta verir
                    Console.WriteLine("\nXeta: Siyahıda olan düzgün bir Şöbe ID-si yazın.");
                    Console.ReadLine();
                }

                // Hər 4 məlumat tamamilə təhlükəsiz və düzgün olduqdan sonra servis vasitəsilə bazaya yazılır
                _employeeService.Add(empName, empSurname, empSalary, selectedDeptId);
                Console.Clear();
                Console.WriteLine("İşçi uğurla elave olundu!");
                System.Threading.Thread.Sleep(1000);
            }
        }

        // 3. BÜTÜN ŞÖBƏLƏRİ GÖSTƏR
        private void DisplayDepartmentsUI()
        {
            Console.Clear(); // Siyahı gəlməzdən əvvəl ekran təmizlənir
            Console.WriteLine("--- BÜTÜN ŞÖBELER ---");

            // Servis vasitəsilə bazadakı bütün şöbələri List şəklində gətiririk
            var allDepts = _departmentService.GetAll();

            // Əgər siyahıda element yoxdursa
            if (allDepts.Count == 0)
            {
                Console.WriteLine("Siyahı boşdur.");
            }
            else
            {
                // Şöbələr bir-bir dövrlə ekrana yazdırılır
                foreach (var d in allDepts)
                {
                    Console.WriteLine($"ID: {d.Id} - Şöbe: {d.Name}");
                }
            }

            Console.WriteLine("\nMenyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine(); // İstifadəçi oxuyub Enter sıxana qədər gözləyir (ekranın dərhal bağlanmasını əngəlləyir)
        }

        // 4. BÜTÜN İŞÇİLƏRİ GÖSTƏR
        private void DisplayEmployeesUI()
        {
            Console.Clear(); // Siyahı gəlməzdən əvvəl ekran təmizlənir
            Console.WriteLine("--- BÜTÜN İŞÇİLER ---");

            // Servis vasitəsilə bazadakı bütün işçiləri listələyirik
            var allEmps = _employeeService.GetAll();

            if (allEmps.Count == 0)
            {
                Console.WriteLine("Siyahı boşdur.");
            }
            else
            {
                foreach (var e in allEmps)
                {
                    // Şöbə adının null olub-olmamasını "?" (Null-conditional) işarəsi ilə sığortalayırıq. 
                    // Əgər işçinin şöbəsi yoxdursa proqram çökmür, sadəcə boş qalır.
                    Console.WriteLine($"ID: {e.Id} | {e.Name} {e.Surname} | Maaş: {e.Salary} AZN | Şöbe: {e.Department?.Name}");
                }
            }

            Console.WriteLine("\nMenyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine(); // İstifadəçi oxuyub Enter sıxana qədər gözləyir
        }

        // 6. İŞÇİNİ SİL
        private void DeleteEmployeeUI()
        {
            Console.Clear();
            Console.WriteLine("=== İŞÇİNİ SİL ===");
            Console.Write("Silmek istediyiniz işçinin ID-sini daxil edin: ");

            // Daxil edilən dəyər tam ədədə (int) çevrilə bilirsə davam edirik
            if (int.TryParse(Console.ReadLine(), out int empId))
            {
                // Servisdəki Delete metodunu çağırırıq. O bizə silinmənin uğurlu olub-olmadığını (true/false) qaytarır
                bool isDeleted = _employeeService.Delete(empId);
                if (isDeleted)
                    Console.WriteLine("\nİşçi sistemden uğurla silindi!");
                else
                    Console.WriteLine("\nXeta: Bu ID-yə uyğun işçi tapılmadı.");
            }
            else
            {
                // ID yerinə hərf və ya simvol yazılarsa xəta verir
                Console.WriteLine("\nXeta: Keçerli bir ID daxil edin.");
            }

            Console.WriteLine("Menyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine();
        }

        // 5. İŞÇİ MƏLUMATLARINI YENİLƏ
        private void UpdateEmployeeUI()
        {
            Console.Clear();
            Console.WriteLine("=== İŞÇİ MELUMATLARINI YENİLE ===");
            Console.Write("Yenilemek istediyiniz işçinin ID-sini daxil edin: ");

            // ID-nin rəqəm olub-olmaması yoxlanılır
            if (!int.TryParse(Console.ReadLine(), out int empId))
            {
                Console.WriteLine("Xeta: Keçerli bir ID daxil edin.");
                Console.ReadLine();
                return;
            }

            Console.Write("Yeni Maaşı daxil edin (AZN): ");
            // Yeni maaşın rəqəm olması və mənfi olmaması yoxlanılır
            if (!decimal.TryParse(Console.ReadLine(), out decimal newSalary) || newSalary <= 0)
            {
                Console.WriteLine("Xeta: Maaş düzgün deyil.");
                Console.ReadLine();
                return;
            }

            Console.Write("Yeni Şöbe ID-sini daxil edin: ");
            // Yeni şöbə ID-sinin rəqəm olması yoxlanılır
            if (!int.TryParse(Console.ReadLine(), out int newDeptId))
            {
                Console.WriteLine("Xeta: Şöbe ID düzgün deyil.");
                Console.ReadLine();
                return;
            }

            // Məlumatlar servisin Update metoduna göndərilir. Əgər bazada belə işçi və şöbə varsa true qayıdır.
            bool isUpdated = _employeeService.Update(empId, newSalary, newDeptId);
            if (isUpdated)
                Console.WriteLine("\nİşçinin melumatları uğurla yeniledi!");
            else
                Console.WriteLine("\nXeta: Bele bir işçi tapılmadı ve ya şöbe ID yanlışdır.");

            Console.WriteLine("Menyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine();
        }

        // 7. STATİSTİKA VƏ HESABATLAR
        private void ShowStatisticsUI()
        {
            Console.Clear();
            Console.WriteLine("=== 📊 STATİSTİKA VE HESABATLAR ===");

            // Hesablama aparmaq üçün bütün işçiləri və şöbələri bazadan çəkirik
            var employees = _employeeService.GetAll();
            var departments = _departmentService.GetAll();

            // Əgər sistemdə işçi yoxdursa, hesablama aparmaq məntəqsizdir, metodu dayandırırıq
            if (employees.Count == 0)
            {
                Console.WriteLine("\nSistemde heç bir işçi yoxdur. Hesablama aparmaq mümkün deyil.");
                Console.WriteLine("Menyuya qayıtmaq üçün Enter sıxın...");
                Console.ReadLine();
                return;
            }

            // 1. Ümumi Büdcə: LINQ-in .Sum() metodu ilə bütün işçilərin maaşlarını toplayırıq
            decimal totalBudget = employees.Sum(e => e.Salary);
            Console.WriteLine($"\n💰 Şirketin aylıq ümumi maaş xerci: {totalBudget} AZN");

            // 2. Ortalama Maaş: LINQ-in .Average() metodu ilə orta statistik maaşı tapırıq. 
            // Math.Round(..., 2) isə vergüldən sonra yalnız 2 rəqəm (qəpik hissəsi) göstərməyi təmin edir.
            decimal avgSalary = employees.Average(e => e.Salary);
            Console.WriteLine($"📈 Şirket üzre ortalama maaş: {Math.Round(avgSalary, 2)} AZN");

            // 3. Ən Yüksək və Ən Aşağı Maaş alan işçi
            // OrderByDescending maaşları çoxdan aza düzür, .First() isə ən birincini (ən çox maaş alanı) götürür
            var highestPaid = employees.OrderByDescending(e => e.Salary).First();
            // OrderBy maaşları azdan çoxa düzür, .First() isə ən birincini (ən az maaş alanı) götürür
            var lowestPaid = employees.OrderBy(e => e.Salary).First();

            // Əgər bu işçilərin şöbəsi yoxdursa "Şöbəsiz" yazır, varsa adını çıxarır
            string highDeptName = highestPaid.Department != null ? highestPaid.Department.Name : "Şöbesiz";
            string lowDeptName = lowestPaid.Department != null ? lowestPaid.Department.Name : "Şöbesiz";

            Console.WriteLine($"\n🌟 En yüksek maaş alan işçi: {highestPaid.Name} {highestPaid.Surname} ({highestPaid.Salary} AZN - {highDeptName})");
            Console.WriteLine($"🐢 En aşağı maaş alan işçi: {lowestPaid.Name} {lowestPaid.Surname} ({lowestPaid.Salary} AZN - {lowDeptName})");

            // 4. Şöbə üzrə işçi sayı
            Console.WriteLine("\n🏢 Şöbeler üzre işçi paylanması:");
            foreach (var dept in departments)
            {
                // .Count() metodu ilə hər şöbənin ID-sinə bərabər olan işçilərin sayını tapırıq
                int empCount = employees.Count(e => e.Department?.Id == dept.Id);
                Console.WriteLine($"   - {dept.Name}: {empCount} nefer");
            }

            Console.WriteLine("\n-----------------------------------");
            Console.WriteLine("Menyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine();
        }

        // 8. İŞÇİ AXTAR (Ad/Soyad üzrə)
        private void SearchEmployeeUI()
        {
            Console.Clear();
            Console.WriteLine("=== 🔍 İŞÇİ AXTARIŞI ===");
            Console.Write("Axtarış üçün ad ve ya soyad daxil edin: ");

            // İstifadəçinin daxil etdiyi sözü .ToLower() ilə tamamilə kiçik hərflərə çeviririk 
            // Beləcə axtarış zamanı böyük/kiçik hərf fərqi (məsələn: "Əli" ilə "əli") problem yaratmır.
            string keyword = Console.ReadLine()?.Trim().ToLower();

            // Axtarış sahəsi boş buraxılıbsa dayandırırıq
            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("\nXeta: Axtarış sözü boş ola bilmez.");
                Console.ReadLine();
                return;
            }

            var allEmps = _employeeService.GetAll();

            // LINQ .Where metodu ilə adında VƏ YA (.Contains) soyadında istifadəçinin yazdığı açar söz keçən işçiləri süzürük
            var results = allEmps.Where(e =>
                e.Name.ToLower().Contains(keyword) ||
                e.Surname.ToLower().Contains(keyword)
            ).ToList();

            // Əgər heç bir uyğunluq tapılmadısa
            if (results.Count == 0)
            {
                Console.WriteLine("\nHeç bir neticə tapılmadı.");
            }
            else
            {
                // Tapılanların sayını və siyahısını ekrana yazdırır
                Console.WriteLine($"\nTapılan neticeler ({results.Count} nefer):");
                foreach (var e in results)
                {
                    Console.WriteLine($"ID: {e.Id} | {e.Name} {e.Surname} | Maaş: {e.Salary} AZN | Şöbe: {e.Department?.Name}");
                }
            }

            Console.WriteLine("\nMenyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine();
        }

        // 9. ŞÖBƏYƏ GÖRƏ İŞÇİLƏRİ FİLTRLƏ
        private void FilterEmployeeByDepartmentUI()
        {
            Console.Clear();
            Console.WriteLine("=== 🏢 ŞÖBEYE GÖRE FİLTRLEME ===");

            var depts = _departmentService.GetAll();
            if (depts.Count == 0)
            {
                Console.WriteLine("\nSistemde hele heç bir şöbe yoxdur.");
                Console.ReadLine();
                return;
            }

            // Süzgəc tətbiq etməzdən əvvəl istifadəçiyə mövcud şöbələri göstəririk
            Console.WriteLine("Mövcud Şöbeler:");
            foreach (var d in depts)
            {
                Console.WriteLine($"  ID: {d.Id} - Şöbe: {d.Name}");
            }

            Console.Write("\nİşçilerini görmek istediyiniz Şöbenin ID-sini yazın: ");

            // Daxil edilən ID-nin rəqəm olub-olmaması yoxlanılır
            if (int.TryParse(Console.ReadLine(), out int deptId))
            {
                var allEmps = _employeeService.GetAll();

                // LINQ .Where ilə yalnız şöbəsinin ID-si istifadəçinin yazdığı ID-yə bərabər olan işçiləri listə yığırıq
                var results = allEmps.Where(e => e.Department?.Id == deptId).ToList();

                if (results.Count == 0)
                {
                    Console.WriteLine("\nBu şöbede hele heç bir işçi yoxdur.");
                }
                else
                {
                    // .First metodu ilə seçilmiş şöbənin adını tapırıq ki, başlığa yaza bilək
                    string deptName = depts.First(d => d.Id == deptId).Name;

                    Console.WriteLine($"\n--- {deptName} şöbesinin işçileri ({results.Count} nefer) ---");
                    foreach (var e in results)
                    {
                        Console.WriteLine($"ID: {e.Id} | {e.Name} {e.Surname} | Maaş: {e.Salary} AZN");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nXeta: Düzgün ID daxil etmediniz.");
            }

            Console.WriteLine("\nMenyuya qayıtmaq üçün Enter sıxın...");
            Console.ReadLine();
        }
    }
}