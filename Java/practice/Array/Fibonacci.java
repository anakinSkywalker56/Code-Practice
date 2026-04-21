public class Fibonacci {
   public static void main(String[] args) {
      int total = 0;
      for (int i = 2; i < 1000; i++) {
         long fib = fib(i);
         if (fib % 2 == 0) { 
            System.out.println(fib);
            total += fib;  
         }
      }
      
      System.out.println("\nTotal:");
      System.out.println(total);
   }
   
   public static long fib(int n) {
      long f[] = new long[n + 2];
      
      f[0] = 0;
      f[1] = 1;
      
      for (int i = 2; i <= n; i++) {
         f[i] = f[i - 1] + f[i - 2];
      }
      
      return f[n];
   }
}