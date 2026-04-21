public class Quiz1{
   private static String firstName, lastName;
   
   public Quiz1(String firstName, String lastName){
      this.firstName = firstName;
      this.lastName = lastName;
   }
   public static String getFirstName(){
      return firstName;
   }
   public String getLastName(){
      return this.lastName;
   }
   public void display(){
      System.out.println("Your name is " + getFirstName() + " " + getLastName() + ".");
      anotherDisplay();
   }
   public static void anotherDisplay(){
      System.out.println("Private Display! " +  getFirstName());
     
   }
}