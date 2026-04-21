public class Calc{
    double x;

    Calc(double x){
        this.x = x;
    }
    public double getX(){
        return this.x;
    }
    public void getAns(){
        double ans1 = getX()/60/60;
        double ans2 = ans1%1*60;
        double ans3 = getX()%60;
        System.out.printf("%.0f:%.0f:%.0f", ans1,ans2,ans3);
        
    }
}