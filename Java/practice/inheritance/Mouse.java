public class Mouse{ ///Parent class 
   //initialization
   int age;
   String name;
   //constructor
   public Mouse(int age, String name){
      this.age = age;
      this.name = name;
   } 
   public String getName(){
      return this.name;
   }
   public int getAge(){
      return this.age;
   }
   public void print(){           //Andriane   13
      System.out.printf("%s %d\n", getName(), getAge());
   }
}
