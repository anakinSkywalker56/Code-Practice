import java.util.Scanner;

public class DemoTees{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      TeeShirt ts = new TeeShirt();
      CustomTee ct = new CustomTee();
            
      System.out.println("Tee Shirt");
      
      System.out.print("Order Num: "); ts.setOrderNum(sc.nextInt());
      System.out.print("Size: "); ts.setSize(sc.next());
      System.out.print("Color: "); ts.setColor(sc.next());
            
      System.out.println("Custom Tee");
      
      System.out.print("Order Num: "); ct.setOrderNum(sc.nextInt());
      System.out.print("Size: "); ct.setSize(sc.next());
      System.out.print("Color: "); ct.setColor(sc.next());
      System.out.print("Slogan: "); ct.setSlogan(sc.next());
      
   
      
      System.out.println("Orders: ");
      
      System.out.printf("""
      Tee Shirt:
      Order Num: %d
      Size: %s
      Color: %s
      Price: %.2f usd
      """, ts.getOrderNum(),ts.getSize(),ts.getColor(), ts.getPrice());
      System.out.printf("""
      Tee Shirt:
      Order Num: %d
      Size: %s
      Color: %s
      Slogan: %s
      Price: %.2f usd
      """, ct.getOrderNum(),ct.getSize(),ct.getColor(), ct.getSlogan(), ct.getPrice());
      
   }
}