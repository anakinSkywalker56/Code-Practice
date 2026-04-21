public class NewFiveLetters{
   private String input;
   
   public NewFiveLetters(String input){
      this.input = input;
   }
   public String getInput(){
      return this.input;
   }
   public String scan(java.util.Scanner sc){
      do{
         System.out.print("Enter 5 letters and numbers: ");
         String in = sc.nextLine();
         this.input = in;
      }while(isValid() == false);
      return this.input;
   }
   public boolean letter(){
      String p = getInput().replaceAll("[^0-9]","").trim();
      boolean b = ((p.length()==5) == true) ? true : false;
      return b;
   }
   public boolean digit(){
      String p = getInput().replaceAll("[^a-zA-Z]","").trim();
      boolean b = ((p.length()==5) == true) ? true : false;
      return b;
   }
   public void display(){
      do{
         
      }
   }
}