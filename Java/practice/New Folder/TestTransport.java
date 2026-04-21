import java.util.*;

public class TestTransport{
   public static void main (String[]args){
      Scanner sc = new Scanner(System.in);

      Ticket t1=null, t2=null, t3=null, t4=null, t5=null;
            
      for(int i=0; i<5; i++){
         int a = sc.nextInt();
         int b = sc.nextInt();
         String c = sc.next();
         String d = sc.next();
         Double e = sc.nextDouble();
         switch(i){
            case 0:
               t1 = new Ticket(a,b,c,d,e);
               break;
            case 1:
               t2 = new Ticket(a,b,c,d,e);
               break;
            case 2:
               t3 = new Ticket(a,b,c,d,e);
               break;
            case 3:
               t4 = new Ticket(a,b,c,d,e);
               break;
            case 4:
               t5 = new Ticket(a,b,c,d,e);
               break;
            default:
               break;
         }
      }
      t1.display();
      t2.display();
      t3.display();
      t4.display();
      t5.display();
      
      System.out.printf("Total of all final fare: %.0f", t1.getFinalPrice()+t2.getFinalPrice()+t3.getFinalPrice()+t4.getFinalPrice()+t5.getFinalPrice());
   }
}