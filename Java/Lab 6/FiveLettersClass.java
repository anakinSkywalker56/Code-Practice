public class FiveLettersClass{
   private String input;
   
   public FiveLettersClass(String input){
      this.input = input;
   }
   public String getInput(){
      return this.input;
   }
   
   // make method to scan
   public String scan(java.util.Scanner sc){
      do{
         System.out.print("Enter string: ");
         this.input = sc.nextLine();
      }
      while(isValid() == false);
      return this.input;
   }
   public boolean isValid(){
      String in = this.input;
      int letter = 0;
      int digit = 0;
  


      // access each letter of the string
      for(int i=0; i<in.length(); i++){
         // then determine if each character is a letter or digit
         char c = in.charAt(i);
         if(Character.isLetter(c)){
            // save the count of each letter to a variable
            letter++;
         }
         else if(Character.isDigit(c)){
            // save each count of digit
            digit++;
         }
      }
      System.out.println("String: " + letter);
      System.out.println("Digit: " + digit);
      
      
      // check if count of letter is 5
      // check if count of digit is 5
      if(letter >= 5 && digit >= 5){
         System.out.println("Success!");
         return true;
      }
      else if(letter < 5 && digit < 5){
         System.out.println("Enter more letters and numbers!");
         return false;
      }
      else if(letter < 5){
         System.out.println("Enter more letters!");
         return false;
      }
      else if(digit < 5){
         System.out.println("Enter more numbers!");
         return false;
      }
      return false;
                        
      
      
    }
}