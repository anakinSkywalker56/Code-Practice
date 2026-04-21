import java.util.*;

public class StackCalc{
   int op1, op2;
   char choice;
   Scanner sc =  new Scanner(System.in);
   
   Stack<Integer> stack = new Stack<Integer>();
   
   public void menu(){
      System.out.print("""
      \n\n
      -------------Menu-------------
      1. Enter + to add
      2. Enter - to subtract
      3. Enter / to divide
      4. Enter * to multiply
      5. Enter % to modulo
      6. Enter e to exit
      
      Enter choice: 
      """);
   }
   public void add(){
      System.out.print("Enter first operand: ");
      int num1 = sc.nextInt();
      stack.push(num1);
      System.out.print("Enter second operand: ");
      int num2 =  sc.nextInt();
      stack.push(num2);
      
      int oper1 = stack.pop(), oper2 = stack.pop();
      int answer = oper1 + oper2;
      System.out.printf("Addition answer: %d\n", answer);
   }
   public void subtract(){
      System.out.print("Enter subtrahend operand: ");
      stack.push(sc.nextInt());
      System.out.print("Enter minuend operand: ");
      stack.push(sc.nextInt());
      
      int oper1 = stack.pop(), oper2 = stack.pop();
      int answer = oper1 - oper2;
      System.out.printf("Subtraction answer: %d\n", answer);
   }
   public void divide(){
      System.out.print("Enter first operand: ");
      stack.push(sc.nextInt());
      System.out.print("Enter second operand: ");
      stack.push(sc.nextInt());
      
      int oper1 = stack.pop(), oper2 = stack.pop();
      int answer = oper1 / oper2;
      System.out.printf("Subtraction answer: %d\n", answer);
   }
   public void multiply(){
      System.out.print("Enter first operand: ");
      stack.push(sc.nextInt());
      System.out.print("Enter second operand: ");
      stack.push(sc.nextInt());
      
      int oper1 = stack.pop(), oper2 = stack.pop();
      int answer = oper1  *oper2;
      System.out.printf("Subtraction answer: %d\n", answer);
   }
   public void modulo(){
      System.out.print("Enter first operand: ");
      stack.push(sc.nextInt());
      System.out.print("Enter second operand: ");
      stack.push(sc.nextInt());
      
      int oper1 = stack.pop(), oper2 = stack.pop();
      int answer = oper1 % oper2;
      System.out.printf("Subtraction answer: %d\n", answer);
   }
}