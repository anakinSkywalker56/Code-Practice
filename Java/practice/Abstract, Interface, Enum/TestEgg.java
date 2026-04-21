public class TestEgg{
   public static void main(String[]args){
      Egg e = new Egg(EggEnum.SUNNYSIDEUP);
      FrontTuyok f = new FrontTuyok();
      BackTuyok b = new BackTuyok();
      
      e.tuyok();
      f.tuyok();
      b.tuyok();
      e.displayinfo();
   }
}