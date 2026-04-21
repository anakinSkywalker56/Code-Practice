public class Capital{
   private int input;
   
   public Capital(int input){
      this.input = input;
   }
   public int getCapital(){
      return this.input;
   }
   public int scan(java.util.Scanner sc){

      System.out.println("         Country               |           Capital");

      System.out.println("[1] Saudi Arabia               |  Riyadh");
      System.out.println("[2] United Kingdom             |  London");
      System.out.println("[3] United States of America   |  Washington");
      System.out.println("[4] Canada                     |  Montereal");
      System.out.println("[5] France                     |  Paris");
      System.out.println("[6] Germany                    |  Berlin");
      System.out.println("[7] italy                      |  Rome");
      System.out.println("[8] Tunisia                    |  Tunis");
      System.out.println("[9] Morocco                    |  Rabat");
      System.out.println("[10] Algeria                   |  Alger");

      int scan = sc.nextInt();
      
      switch(scan){
         case 1:
            System.out.println("Saudi Arabia Capital, Riyadh");
            break;
         case 2:
            System.out.println("United Kingdom Capital, London");
            break;
         case 3:
            System.out.println("United States of America Capital, Washington");
            break;
         case 4:
            System.out.println("Canada Capital, Montereal");
            break;
         case 5:
            System.out.println("France Capital, Paris");
            break;
         case 6:
            System.out.println("Germany Capital, Berlin");
            break;
         case 7:
            System.out.println("italy Capital, Rome");
            break;
         case 8:
            System.out.println("Tunisia Capital, Tunis");
            break;
         case 9:
            System.out.println("Morocco Capital, Rabat");
            break;
         case 10:
            System.out.println("Algeria Capital, Rabat");
            break;        
         default: 
            System.out.println("Invalid input!"); 
            break;
            
                   
      }
      return scan; 
   }
}