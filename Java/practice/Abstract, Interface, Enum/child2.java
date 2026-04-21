public class child2 extends Parent{
   
   public child2(int base, int height){
    super(base,height);
   }
   
   @Override
   public void area(){
    int ans = getBase() * getBase();
    System.out.printf("The area of the Triangle is: ", ans);   
   }
}