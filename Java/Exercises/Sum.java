import java.util.Arrays;

public class Sum{
    public static void main(String[] args) {
        int sum = 0;
        System.out.println(Arrays.toString(args));
        for(int i = 0; i < args.length; i++){
            sum += Integer.parseInt(args[i]);
        }

        System.out.println("The sum is " + sum);
    }
}