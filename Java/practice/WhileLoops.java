public class WhileLoops{
   private int input;
   
   public WhileLoops(int input){
      this.input = input;
   }
   public int getInput(){
      return this.input;
   }
   public void displayInput(){
      int n = getInput();
      switch(n){
         case 1:
            while(n <= 5){
               System.out.println("One");
               n++;
            }
            System.out.println("Done");
            break;
         case 2: 
            do{
               System.out.println("do");
               n++;
            }
            while(n <= 5);
      }
   }
}