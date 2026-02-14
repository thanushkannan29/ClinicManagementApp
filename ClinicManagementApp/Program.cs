using ClinicManagementBLLibrary;
using ClinicManagementBLLibrary.Interfaces;
using ClinicManagementDALLibrary;
using ClinicManagementDALLibrary.Interfaces;
using ClinicManagementModelsLibrary;
using ClinicManagementApp.MenuandServices;

namespace ClinicManagementApp
{
    internal class Program
    {
        MenuandServices.MenuServices menuandServices = new MenuandServices.MenuServices();

        IDoctorService doctorService;
        IPatientService patientService;
        IAppointmentService doctorAppointmentService;
        IAppointmentService patientAppointmentService;
        ISpecialityService specialityService;
        IAdminServices adminServices;
        Program()
        {
            IRepository<int, Doctor> doctorRepository = new DoctorRepository();
            IRepository<int, Patient> patientRepository = new PatientRepository();
            IRepository<int, Appointment> appointmentRepository = new AppointmentRepository();
            IRepository<int, Speciality> specialityRepository = new SpecialityRepository();
            specialityService = new SpecialityService(specialityRepository);
            doctorService = new DoctorService(doctorRepository, appointmentRepository, specialityService);
            patientService = new PatientService(patientRepository, appointmentRepository,  doctorService);
            doctorAppointmentService = new DoctorService(doctorRepository, appointmentRepository, specialityService);
            patientAppointmentService = new PatientService(patientRepository, appointmentRepository,  doctorService);
            

        }
        void PrrofOfWork()
        {
            try
            {
                int choice;
                do
                {
                    menuandServices.MainMenu();
                    choice = menuandServices.TakeSwitchInput();

                    switch (choice)
                    {
                        case 1:
                            // Admin portal loop
                            try
                            {
                                int adminChoice;
                                do
                                {
                                    menuandServices.Admin_Login_Protal_Menu();
                                    adminChoice = menuandServices.TakeSwitchInput();

                                    switch (adminChoice)
                                    {
                                        case 1:
                                            // Add doctor
                                            try
                                            {
                                                menuandServices.MenuAddDoctor();
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Add Doctor error: " + ex.Message);
                                            }
                                            break;
                                        case 2:
                                            // Add patient (placeholder)
                                            Console.WriteLine("Add Patient");
                                            try
                                            {//need to implement the menu and services for adding patient
                                                menuandServices.MenuAddPatient();
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Add Patient error: " + ex.Message);
                                            }
                                            break;
                                        case 3:
                                            // Book appointment 
                                            try
                                            {
                                                menuandServices.AddAppointment();
                                            }
                                            catch(Exception ex)
                                            {
                                                Console.WriteLine("Add Appoinment error"+ex.Message);
                                            }
                                            break;
                                        case 4:
                                            // Add speciality
                                            try
                                            {
                                                menuandServices.AddSpeciality();
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Add Speciality error: " + ex.Message);
                                            }
                                            break;
                                        case 5:
                                            // Show all doctors
                                            try
                                            {
                                                menuandServices.ShowAllDoctors();
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Show Doctors error: " + ex.Message);
                                            }
                                            break;
                                        case 6:
                                            // Show all patients 
                                            try
                                            {
                                                menuandServices.ShowAllPatient();
                                                    
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Show Patient error: " + ex.Message);
                                            }
                                            
                                            break;
                                            case 7:
                                            try
                                            {
                                                menuandServices.ListallAppoinment();

                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine("Show all Appoinments error: " + ex.Message);
                                            }
                                            break;
                                        case 8:
                                            // Return to main menu
                                            
                                            break;
                                        default:
                                            Console.WriteLine("Invalid choice in Admin Portal. Please try again.");
                                            break;
                                    }
                                } while (adminChoice != 8);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Admin Portal error: " + ex.Message);
                            }
                            break;

                        case 2:
                            // Doctor portal (placeholder)
                            try
                            {
                                menuandServices.Doctor_Login_Protal_Menu();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Doctor Portal error: " + ex.Message);
                            }

                            break;

                        case 3:
                            // Patient portal (placeholder)
                            try
                            {
                                menuandServices.Patient_Login_Protal_Menu();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Doctor Portal error: " + ex.Message);
                            }
                            break;

                        case 4:
                            // Exit
                            
                            break;

                        default:
                            Console.WriteLine("Invalid choice in main Menu. Please try again.");
                            break;
                    }
                } while (choice != 4);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

            Console.WriteLine("All done Bye See you Later");
        

        }


        static void Main(string[] args)
        {
           new Program().PrrofOfWork();
        }
    }
}
