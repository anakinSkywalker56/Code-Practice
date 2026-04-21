public class Calc{
   private int input1, input2;
   
   public Calc(int input1, int input2){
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
      System.out.print("Enter number 1: ");
      int a = sc.nextInt();
      System.out.print("Enter number 2: ");
      int b = sc.nextInt();
      
      System.out.println("A - Addition");
      System.out.println("S - Subtraction");
      System.out.println("M - Multiplication");
      System.out.println("D - Division");

      System.out.print("Enter a character for the operation: ");
      int c = sc.next().charAt(0);
      
      switch(c){
         case 'A':
            System.out.printf("The answer is: %d", a+b);
            break;
         case 'S':
            System.out.printf("The answer is: %d", a-b);
            break;
         case 'M':
            System.out.printf("The answer is: %d", a*b);
            break;
         case 'D':
            System.out.printf("The answer is: %d", a/b);
            break;  
         default:     
            System.out.println("Invalid input :(");
            break;
      }
      return a+b;
   }
}