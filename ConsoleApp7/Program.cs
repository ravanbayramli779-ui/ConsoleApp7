using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HospitalAppointmentSystem
{
    // Seçim düzgün edilmədikdə işləyən Exception
    class InvalidChoiceException : Exception
    {
        public InvalidChoiceException(string message)
            : base(message)
        {
        }
    }

    // Seçilmiş saat rezerv olunubsa işləyən Exception
    class ReservedTimeException : Exception
    {
        public ReservedTimeException(string message)
            : base(message)
        {
        }
    }

    // Tarix düzgün daxil edilmədikdə işləyən Exception
    class InvalidAppointmentDateException : Exception
    {
        public InvalidAppointmentDateException(string message)
            : base(message)
        {
        }
    }

    // Xəstə məlumatları
    class Patient
    {
        public string Id { get; set; } =
            Guid.NewGuid().ToString();

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string FullName
        {
            get
            {
                return Name + " " + Surname;
            }
        }

        public Patient(
            string name,
            string surname,
            string email,
            string phone)
        {
            Name = name;
            Surname = surname;
            Email = email;
            Phone = phone;
        }
    }

    // Həkim məlumatları
    class Doctor
    {
        public string Id { get; set; } =
            Guid.NewGuid().ToString();

        public string Name { get; set; }
        public string Surname { get; set; }
        public int Experience { get; set; }

        public string FullName
        {
            get
            {
                return Name + " " + Surname;
            }
        }

        public Doctor(
            string name,
            string surname,
            int experience)
        {
            Name = name;
            Surname = surname;
            Experience = experience;
        }

        public override string ToString()
        {
            return FullName +
                   " | İş təcrübəsi: " +
                   Experience +
                   " il";
        }
    }

    // Şöbə məlumatları
    class Department
    {
        public string Id { get; set; } =
            Guid.NewGuid().ToString();

        public string Name { get; set; }

        public List<Doctor> Doctors { get; set; }

        public Department(string name)
        {
            Name = name;
            Doctors = new List<Doctor>();
        }
    }

    // Rezervasiya məlumatları
    class Appointment
    {
        public string Id { get; set; } =
            Guid.NewGuid().ToString();

        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public Department Department { get; set; }

        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }

        public DateTime CreatedDate { get; set; }

        public Appointment(
            Patient patient,
            Doctor doctor,
            Department department,
            DateTime appointmentDate,
            string appointmentTime)
        {
            Patient = patient;
            Doctor = doctor;
            Department = department;
            AppointmentDate = appointmentDate;
            AppointmentTime = appointmentTime;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return
                "Xəstə: " + Patient.FullName +
                "\nŞöbə: " + Department.Name +
                "\nHəkim: " + Doctor.FullName +
                "\nTarix: " +
                AppointmentDate.ToString("dd.MM.yyyy") +
                "\nSaat: " + AppointmentTime +
                "\nRezervasiya vaxtı: " +
                CreatedDate.ToString("dd.MM.yyyy HH:mm");
        }
    }

    // Xəstəxana məlumatları
    class Hospital
    {
        public string Id { get; set; } =
            Guid.NewGuid().ToString();

        public string Name { get; set; }

        public List<Department> Departments { get; set; }
        public List<Appointment> Appointments { get; set; }

        public Hospital(string name)
        {
            Name = name;
            Departments = new List<Department>();
            Appointments = new List<Appointment>();
        }

        // Saatın rezerv olunub-olunmadığını yoxlayır
        public bool IsTimeReserved(
            string doctorId,
            DateTime date,
            string time)
        {
            foreach (Appointment appointment in Appointments)
            {
                bool sameDoctor =
                    appointment.Doctor.Id == doctorId;

                bool sameDate =
                    appointment.AppointmentDate.Date == date.Date;

                bool sameTime =
                    appointment.AppointmentTime == time;

                if (sameDoctor && sameDate && sameTime)
                {
                    return true;
                }
            }

            return false;
        }

        // Yeni rezervasiya yaradır
        public Appointment CreateAppointment(
            Patient patient,
            Doctor doctor,
            Department department,
            DateTime date,
            string time)
        {
            if (IsTimeReserved(doctor.Id, date, time))
            {
                throw new ReservedTimeException(
                    "Bu vaxt artıq rezerv olunub. " +
                    "Zəhmət olmasa başqa vaxt seçin.");
            }

            Appointment appointment =
                new Appointment(
                    patient,
                    doctor,
                    department,
                    date,
                    time);

            Appointments.Add(appointment);

            return appointment;
        }
    }

    class Program
    {
        static string[] appointmentTimes =
        {
            "09:00-11:00",
            "12:00-14:00",
            "15:00-17:00"
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Hospital hospital = CreateHospital();

            while (true)
            {
                Console.Clear();

                Console.WriteLine(
                    "==========================================");

                Console.WriteLine(
                    "     XƏSTƏXANA QƏBUL SİSTEMİ");

                Console.WriteLine(
                    "==========================================");

                Console.WriteLine();
                Console.WriteLine("1. Yeni qəbul rezerv etmək");
                Console.WriteLine("2. Bütün rezervasiyaları göstərmək");
                Console.WriteLine("0. Proqramdan çıxmaq");

                Console.WriteLine();
                Console.Write("Seçiminizi daxil edin: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateNewAppointment(hospital);
                            break;

                        case "2":
                            ShowAllAppointments(hospital);
                            break;

                        case "0":
                            Console.WriteLine();
                            Console.WriteLine(
                                "Proqram dayandırıldı.");

                            return;

                        default:
                            throw new InvalidChoiceException(
                                "Yanlış seçim etdiniz.");
                    }
                }
                catch (InvalidChoiceException exception)
                {
                    ShowError(exception.Message);
                    Wait();
                }
                catch (Exception exception)
                {
                    ShowError(
                        "Gözlənilməz xəta baş verdi: " +
                        exception.Message);

                    Wait();
                }
            }
        }

        // Xəstəxananı, şöbələri və həkimləri yaradır
        static Hospital CreateHospital()
        {
            Hospital hospital =
                new Hospital("Mərkəzi Klinika");

            Department pediatrics =
                new Department("Pediatriya");

            pediatrics.Doctors.Add(
                new Doctor(
                    "Həsən",
                    "Məmmədov",
                    12));

            pediatrics.Doctors.Add(
                new Doctor(
                    "Leyla",
                    "Əliyeva",
                    8));

            pediatrics.Doctors.Add(
                new Doctor(
                    "Murad",
                    "Hüseynov",
                    5));

            Department traumatology =
                new Department("Travmatologiya");

            traumatology.Doctors.Add(
                new Doctor(
                    "Orxan",
                    "Quliyev",
                    15));

            traumatology.Doctors.Add(
                new Doctor(
                    "Nigar",
                    "Süleymanova",
                    9));

            Department dentistry =
                new Department("Stomatologiya");

            dentistry.Doctors.Add(
                new Doctor(
                    "Elvin",
                    "İsmayılov",
                    10));

            dentistry.Doctors.Add(
                new Doctor(
                    "Aysel",
                    "Rzayeva",
                    7));

            dentistry.Doctors.Add(
                new Doctor(
                    "Tural",
                    "Kərimov",
                    6));

            dentistry.Doctors.Add(
                new Doctor(
                    "Günel",
                    "Abbasova",
                    11));

            hospital.Departments.Add(pediatrics);
            hospital.Departments.Add(traumatology);
            hospital.Departments.Add(dentistry);

            return hospital;
        }

        static void CreateNewAppointment(Hospital hospital)
        {
            Console.Clear();

            Console.WriteLine(
                "===== YENİ QƏBUL REZERVASİYASI =====");

            Console.WriteLine();

            Patient patient = ReadPatientInformation();

            Department department =
                SelectDepartment(hospital);

            Doctor doctor =
                SelectDoctor(department);

            DateTime appointmentDate =
                ReadAppointmentDate();

            SelectAppointmentTime(
                hospital,
                patient,
                department,
                doctor,
                appointmentDate);
        }

        // İstifadəçi məlumatlarını alır
        static Patient ReadPatientInformation()
        {
            Console.WriteLine(
                "----- İSTİFADƏÇİ MƏLUMATLARI -----");

            string name =
                ReadRequiredText("Adınızı daxil edin: ");

            string surname =
                ReadRequiredText("Soyadınızı daxil edin: ");

            string email = ReadEmail();

            string phone =
                ReadRequiredText(
                    "Telefon nömrənizi daxil edin: ");

            return new Patient(
                name,
                surname,
                email,
                phone);
        }

        // Şöbə seçimi
        static Department SelectDepartment(
            Hospital hospital)
        {
            Console.Clear();

            Console.WriteLine("===== ŞÖBƏ SEÇİMİ =====");
            Console.WriteLine();

            for (int i = 0;
                 i < hospital.Departments.Count;
                 i++)
            {
                Department department =
                    hospital.Departments[i];

                Console.WriteLine(
                    (i + 1) + ". " +
                    department.Name +
                    " | Həkim sayı: " +
                    department.Doctors.Count);
            }

            Console.WriteLine();

            int choice = ReadChoice(
                "Şöbə seçin: ",
                1,
                hospital.Departments.Count);

            return hospital.Departments[choice - 1];
        }

        // Həkim seçimi
        static Doctor SelectDoctor(
            Department department)
        {
            Console.Clear();

            Console.WriteLine(
                "===== HƏKİM SEÇİMİ =====");

            Console.WriteLine(
                "Şöbə: " + department.Name);

            Console.WriteLine();

            for (int i = 0;
                 i < department.Doctors.Count;
                 i++)
            {
                Console.WriteLine(
                    (i + 1) + ". " +
                    department.Doctors[i]);
            }

            Console.WriteLine();

            int choice = ReadChoice(
                "Həkim seçin: ",
                1,
                department.Doctors.Count);

            return department.Doctors[choice - 1];
        }

        // Tarix daxil edilir
        static DateTime ReadAppointmentDate()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine(
                    "===== TARİX SEÇİMİ =====");

                Console.WriteLine();

                Console.WriteLine(
                    "Tarixi gün.ay.il formatında daxil edin.");

                Console.WriteLine(
                    "Məsələn: 25.07.2026");

                Console.WriteLine();

                Console.Write(
                    "Qəbul tarixini daxil edin: ");

                string input = Console.ReadLine();

                try
                {
                    DateTime date;

                    bool result =
                        DateTime.TryParseExact(
                            input,
                            "dd.MM.yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out date);

                    if (result == false)
                    {
                        throw new InvalidAppointmentDateException(
                            "Tarix düzgün formatda deyil.");
                    }

                    if (date.Date < DateTime.Today)
                    {
                        throw new InvalidAppointmentDateException(
                            "Keçmiş tarixə qəbul seçmək olmaz.");
                    }

                    return date;
                }
                catch (
                    InvalidAppointmentDateException exception)
                {
                    ShowError(exception.Message);
                    Wait();
                }
            }
        }

        // Saat seçimi rekursiya ilə həyata keçirilir
        static void SelectAppointmentTime(
            Hospital hospital,
            Patient patient,
            Department department,
            Doctor doctor,
            DateTime appointmentDate)
        {
            Console.Clear();

            Console.WriteLine(
                "===== QƏBUL SAATI SEÇİMİ =====");

            Console.WriteLine();

            Console.WriteLine(
                "Xəstə: " + patient.FullName);

            Console.WriteLine(
                "Şöbə: " + department.Name);

            Console.WriteLine(
                "Həkim: " + doctor.FullName);

            Console.WriteLine(
                "Tarix: " +
                appointmentDate.ToString("dd.MM.yyyy"));

            Console.WriteLine();

            int reservedCount = 0;

            for (int i = 0;
                 i < appointmentTimes.Length;
                 i++)
            {
                string time = appointmentTimes[i];

                bool isReserved =
                    hospital.IsTimeReserved(
                        doctor.Id,
                        appointmentDate,
                        time);

                string status;

                if (isReserved)
                {
                    status = "Rezerv olunub";
                    reservedCount++;
                }
                else
                {
                    status = "Rezerv olunmayıb";
                }

                Console.WriteLine(
                    (i + 1) + ". " +
                    time + " - " +
                    status);
            }

            // Həmin gün üçün bütün saatlar tutulubsa
            if (reservedCount == appointmentTimes.Length)
            {
                Console.WriteLine();

                ShowError(
                    "Bu həkimin seçilmiş tarixdə " +
                    "bütün qəbul saatları rezerv olunub.");

                Console.WriteLine(
                    "Başqa tarix seçməlisiniz.");

                Wait();

                DateTime newDate =
                    ReadAppointmentDate();

                SelectAppointmentTime(
                    hospital,
                    patient,
                    department,
                    doctor,
                    newDate);

                return;
            }

            Console.WriteLine();
            Console.WriteLine(
                "4. Başqa tarix seçmək");

            Console.WriteLine(
                "0. Əsas menyuya qayıtmaq");

            Console.WriteLine();

            try
            {
                int choice = ReadChoice(
                    "Saat seçin: ",
                    0,
                    4);

                if (choice == 0)
                {
                    return;
                }

                if (choice == 4)
                {
                    DateTime newDate =
                        ReadAppointmentDate();

                    SelectAppointmentTime(
                        hospital,
                        patient,
                        department,
                        doctor,
                        newDate);

                    return;
                }

                string selectedTime =
                    appointmentTimes[choice - 1];

                Appointment appointment =
                    hospital.CreateAppointment(
                        patient,
                        doctor,
                        department,
                        appointmentDate,
                        selectedTime);

                Console.Clear();

                Console.WriteLine(
                    "==========================================");

                Console.WriteLine(
                    "      REZERVASİYA UĞURLA TAMAMLANDI");

                Console.WriteLine(
                    "==========================================");

                Console.WriteLine();

                Console.WriteLine(
                    "Təşəkkürlər, " +
                    patient.FullName + "!");

                Console.WriteLine();

                Console.WriteLine(
                    "Siz " +
                    appointment.AppointmentDate
                        .ToString("dd.MM.yyyy") +
                    " tarixində, saat " +
                    appointment.AppointmentTime +
                    " üçün " +
                    doctor.FullName +
                    " həkimin qəbuluna yazıldınız.");

                Console.WriteLine();

                Console.WriteLine(
                    "Rezervasiya Id: " +
                    appointment.Id);

                Wait();
            }
            catch (ReservedTimeException exception)
            {
                ShowError(exception.Message);
                Wait();

                // Rezerv olunmuş vaxt seçilərsə
                // metod yenidən özünü çağırır
                SelectAppointmentTime(
                    hospital,
                    patient,
                    department,
                    doctor,
                    appointmentDate);
            }
            catch (InvalidChoiceException exception)
            {
                ShowError(exception.Message);
                Wait();

                SelectAppointmentTime(
                    hospital,
                    patient,
                    department,
                    doctor,
                    appointmentDate);
            }
        }

        // Bütün rezervasiyaları göstərir
        static void ShowAllAppointments(
            Hospital hospital)
        {
            Console.Clear();

            Console.WriteLine(
                "===== BÜTÜN REZERVASİYALAR =====");

            Console.WriteLine();

            if (hospital.Appointments.Count == 0)
            {
                Console.WriteLine(
                    "Hazırda heç bir rezervasiya yoxdur.");

                Wait();
                return;
            }

            List<Appointment> sortedAppointments =
                hospital.Appointments
                    .OrderBy(appointment =>
                        appointment.AppointmentDate)
                    .ThenBy(appointment =>
                        appointment.AppointmentTime)
                    .ToList();

            foreach (
                Appointment appointment
                in sortedAppointments)
            {
                Console.WriteLine(appointment);

                Console.WriteLine(
                    "------------------------------------------");
            }

            Wait();
        }

        // Boş mətn daxil edilməsinin qarşısını alır
        static string ReadRequiredText(string message)
        {
            while (true)
            {
                Console.Write(message);

                string value = Console.ReadLine();

                try
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new Exception(
                            "Bu məlumat boş ola bilməz.");
                    }

                    return value.Trim();
                }
                catch (Exception exception)
                {
                    ShowError(exception.Message);
                }
            }
        }

        // Email yoxlanışı
        static string ReadEmail()
        {
            while (true)
            {
                Console.Write(
                    "Email ünvanınızı daxil edin: ");

                string email = Console.ReadLine();

                try
                {
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        throw new Exception(
                            "Email boş ola bilməz.");
                    }

                    if (!email.Contains("@") ||
                        !email.Contains("."))
                    {
                        throw new Exception(
                            "Email düzgün formatda deyil.");
                    }

                    return email.Trim();
                }
                catch (Exception exception)
                {
                    ShowError(exception.Message);
                }
            }
        }

        // Rəqəm seçimini yoxlayır
        static int ReadChoice(
            string message,
            int minimum,
            int maximum)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                try
                {
                    int choice;

                    bool result =
                        int.TryParse(input, out choice);

                    if (result == false)
                    {
                        throw new InvalidChoiceException(
                            "Seçim rəqəm olmalıdır.");
                    }

                    if (choice < minimum ||
                        choice > maximum)
                    {
                        throw new InvalidChoiceException(
                            minimum + "-" +
                            maximum +
                            " aralığında seçim edin.");
                    }

                    return choice;
                }
                catch (
                    InvalidChoiceException exception)
                {
                    ShowError(exception.Message);
                }
            }
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor =
                ConsoleColor.Red;

            Console.WriteLine();
            Console.WriteLine(message);

            Console.ResetColor();
        }

        static void Wait()
        {
            Console.WriteLine();
            Console.WriteLine(
                "Davam etmək üçün Enter basın...");

            Console.ReadLine();
        }
    }
}