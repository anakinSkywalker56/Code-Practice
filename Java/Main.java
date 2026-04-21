import java.util.*;

public class Main{
    public static void main(String[]args){
        Scanner sc = new Scanner(System.in);
        double x;
        
        x = sc.nextDouble();
       
        Calc sum = new Calc(x);
        sum.getAns();
    }
}