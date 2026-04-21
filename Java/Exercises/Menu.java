import java.util.*;

public class Menu {
    public static void main (String[]args) {
        Scanner scan = new Scanner (System.in);
        int option;

        char continueOption;

        Order o = new Order ();

        do {
            o.menu();
            System.out.println("Choose an option: ");
            option = scan.nextInt();

            switch (option) {
                case 1:
                break;

                case 2:
                break;
            }

            System.out.print("Do you want to try again? ");
            continueOption = scan.next().charAt(0);
        } while (continueOption == 'Y' || continueOption == 'y');
    }
}