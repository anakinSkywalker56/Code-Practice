import java.util.Scanner;

public class Input{
    public static void main(String[]args){
        Scanner sc = new Scanner(System.in);
        calcMethod cal = new calcMethod(0);

        System.out.println();
        cal.input(sc);
        sc.close();
    }
}