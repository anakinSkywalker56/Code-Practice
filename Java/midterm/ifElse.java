public class ifElse{
   private int input1, input2;
   
   public ifElse(int input1, int input2){
      this.input1 = input1;
      this.input2 = input2;
   }
   public int getInput1(){
      return this.input1;
   }
   public int getInput2(){
      return this.input2;
   }   
   public int scan(java.util.Scanner sc){
      System.out.print("Enter two integer numbers: ");
      int a = sc.nextInt();
      int b = sc.nextInt();
      
      System.out.println("************************");
      System.out.println("*                      *");
      System.out.println("*1. Sum                 ");
      System.out.println("*2. Sum and average    *");
      System.out.println("*3. Sum, average, max, and min");
      
      System.out.print("Choose your option [1,2,3]: ");
      int c = sc.nextInt();
      
      switch(c){
         case 1: 
            System.out.printf("Sum       : %d", (a+b));
            break;
         case 2:
            System.out.printf("Sum       : %d\n", (a+b));
            System.out.printf("Average   : %d", (a+b)/2);
            break;
         case 3:
            System.out.printf("Sum       : %d\n", (a+b));
            System.out.printf("Average   : %d\n", (a+b)/2);
            System.out.printf("Max       : %d\n", Math.max(a,b));
            System.out.printf("Min       : %d", Math.min(a,b));
            break;
         default:
            System.out.println("Invalid input!");
            break;   
      }
      return a+b;
   }
}