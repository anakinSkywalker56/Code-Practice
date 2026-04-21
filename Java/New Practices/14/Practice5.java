public class Practice5{
   int count1 = 0, count2 = 0, count = 0;
   public void display(){
      System.out.println(count);
   }
   public void valid(int i, String brackets){
      if(brackets.charAt(i) == '{'){
         count1++;
      }
      else if(brackets.charAt(i) == '}'){
         count2++;
      }
      
      if(count1 <= count2){
         count = count1*2;
      }else{
         count = count2*2;
      }
   }
   
   public static void main(String[] args){
      Practice5 v = new Practice5();
      String brackets = "{}{{}}}}}";
      for(int i=0; i<brackets.length(); i++){
         System.out.print(brackets.charAt(i));
         v.valid(i, brackets);
      }
      System.out.println();
      v.display();
   }
}