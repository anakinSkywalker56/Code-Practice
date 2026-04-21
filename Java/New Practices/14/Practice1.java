import java.util.*;

public class Practice1{
   public boolean isPrime(int num){
      // checks for special cases like 0 && 1
      if (num <= 1){
         return false;
      }
      // This loops up to hypothetically half of the number
      for(int i=2; i <= Math.sqrt(num); i++){
         // this is literally even number checker, its so weird the fuck
         if(num % i == 0){
             return false;
          }
       }
      return true;
   }
   
   
   public void primes(int x, int y){
      while(x <= y){
         if(isPrime(x) && isPrime(reverseNumber(x))){
            System.out.printf("%d, ", x);
         }
         x++;
      }
      
   }
   
   
   public int reverseNumber(int x){
      int reversed = 0;
      while(x != 0) {
    
      // get last digit from num
      int digit = x % 10;
      reversed = reversed * 10 + digit;
   
         // remove the last digit from num
         x /= 10;
      }
      return reversed;
   }
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      Practice1 p = new Practice1();
      
      System.out.print("Input X: ");
      int x = sc.nextInt();
      System.out.print("Input Y: ");
      int y = sc.nextInt();
      System.out.print("Output: ");
      p.primes(x,y);
   }
}