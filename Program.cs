using System;

namespace Program
{
    class MyProgram
    {
        static void Main(string[] args)
        {
            string username = "";
            double solde = 0;

            Console.WriteLine("what is your name");
            username = Console.ReadLine();
            Console.WriteLine("enter solde inistial");
            solde = Convert.ToDouble(Console.ReadLine());
            int choice = 0;
            string history = "";

            do
            {
                Console.WriteLine("============================");
                Console.WriteLine($"welcome {username} \nBalance : {solde} DH");
                Console.WriteLine("============================");
                Console.WriteLine("1 - déposer de l’argent");
                Console.WriteLine("2 - retirer de l’argent");
                Console.WriteLine("3 - consulter le solde");
                Console.WriteLine("4 - calculer une épargne mensuelle");
                Console.WriteLine("5 - afficher l’historique des opérations");
                Console.WriteLine("6 - fermer l’application");

                Console.WriteLine("Choise number to start");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Amount to deposit:");
                        double depos = Convert.ToDouble(Console.ReadLine());
                        if (depos <= 0)
                        {
                            Console.WriteLine("Amount to deposit need to be positive");
                        }
                        else
                        {
                            solde += depos;
                            Console.WriteLine($"new solde is {solde}");
                            history += "Deposit: +" + depos + " DH\n";
                        }

                        break;
                    case 2:
                        Console.WriteLine("Amount to retirer:");
                        double reduce = Convert.ToDouble(Console.ReadLine());
                        if (reduce > solde || reduce <= 0)
                        {
                            Console.WriteLine("Amount to reduce need to be less or eqwal than your balance");
                        }
                        else
                        {
                            solde -= reduce;
                            Console.WriteLine($"new solde is {solde}");
                            history += "Withdraw: -" + reduce + " DH\n";
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Your solde is {solde}");
                        break;
                    case 4:
                        Console.WriteLine("How mush you want to save : ");
                        double solde_saved = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("for how long : ");
                        int date_end = Convert.ToInt32(Console.ReadLine());
                        double solde_got = 0;
                        for (int i = 1 ; i <= date_end ; i++)
                        {
                            solde_got += solde_saved;
                            Console.WriteLine($"Mounth {i} solde saved is {solde_got}");
                        }
                        break;
                    case 5:
                        Console.WriteLine(history);
                        break;
                    case 6:
                        Console.WriteLine($"Good by Mr/Mis {username}");
                        break;
                    default:
                        Console.WriteLine("choise a number from 1 - 5 to strat 6 to exit");
                        break;
                }
            } while (choice != 6);
        }
    }
}