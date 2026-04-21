import java.util.*;
import java.io.IOException;

public class Scholarship{
   private String name;
   private int units;
   
   public void setName(String name){
      this.name = name;
   }
   public void setUnits(int units){
      this.units = units;
   }
   public String getName(){
      return name;
   }
   public int getUnits(){
      return units;
   }
   public void getInputs(){
      Scanner sc = new Scanner(System.in);
      boolean repeat;
      
      System.out.print("Enter name: ");
      String name_input = sc.next();
      setName(name_input);
      
      do{
         repeat = false;
         try{
         System.out.print("Enter Units: ");
         int unit_input = sc.nextInt();
         setUnits(unit_input);
         }
         catch (Exception e){
            System.out.println("Please enter a string name");
            repeat = true;
            break;
         }
      }while(repeat = true);
      
            
      System.out.print("""
      Select Scholarship type:
      1. Presidential Scholarship
      2. Academic Scholarship
      3. Department Scholarship
      4. Regular Student
      """);
      
      int choice = sc.nextInt();
      
      switch(choice){
         case 1:
            printDiscount("Presidential Scholarship", 1);
            break;
         case 2:
            printDiscount("Academic Scholarship", .75);
            break;
         case 3:
            printDiscount("Department Scholarship", .50);
            break;
         case 4:
            printDiscount("Regular Student", 0);
            break;
      }
   }
   
   public void printDiscount(String scholarship, double discount){
      
      // no discount tuition
      double nd = ((getUnits() * 450) + 1500 + 900 + 500);
      // discounted
      double tuition = nd - (nd * discount);
   
      System.out.printf("\nName: %s", getName());
      System.out.printf("\nUnits: %d", getUnits());
      System.out.printf("\nScholarship type: %s", scholarship);
      System.out.printf("\nDiscount: %.0f%%", discount * 100);
      System.out.printf("\nTuition: %.2f", tuition);
   }
}