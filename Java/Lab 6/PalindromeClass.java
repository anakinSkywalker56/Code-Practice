public class PalindromeClass{
   private String input;
   
   public PalindromeClass(String input){
      this.input = input;
   }
   public String getInput(){
      return this.input;
   }
   public String scan(java.util.Scanner sc){
      String in = sc.nextLine();
      this.input = in;
      return this.input;
   }
   public void cleanup(){
      StringBuilder sb = new StringBuilder();
      String p = getInput().replaceAll("[^a-zA-Z-0-9]","").trim().toUpperCase();
      //ignoreCase(); to ignore capitalization
      
      sb.append(p);
      sb.reverse();
      
      String result = (p.contentEquals(sb) == true ) ? "Palindrome" : "Not a Palindrome";
      System.out.println(result);
   }
}