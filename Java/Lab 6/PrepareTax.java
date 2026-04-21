import java.util.*;


public class PrepareTax{
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        TaxReturn tr = new TaxReturn("", "", "", "", "",
                                                      "", "", 0, "", 0.00);
        tr.scan(sc); 
        tr.taxReturn();
    }

}