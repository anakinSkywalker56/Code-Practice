import java.util.*;

public class DemoFile
{
    String arr[][] = new String[5][2];
    String prodName;====
    //     this.arr = arr;
    // }

    public void populate()
    {
        for(int a=0; a<5; a++)
        {
            System.out.println("Enter a Product: ");

            arr[a][0] = sc.nextLine();
            System.out.println("Enter a Price of product: ");
            arr[a][1] = sc.nextLine();
        } 
    }
    public void search()
    {
        System.out.print("Enter product to search: ");
        prodName = sc.nextLine();
        boolean found = false;
        for(int a=0; a<5; a++)
        {
            if(prodName.equals(arr[a][0]))
            {
            
                System.out.print(arr[a][1]);
                found=true;
            }
        }
        if(!found)
        {
            System.out.println("Not Found");
        }
    }
    public void disp()
    {
        int sum=0;
        System.out.println("-------");
        for(int a=0; a<5; a++)
        {
            System.out.println(arr[a][0]+" : "+arr[a][1]);
            sum+=Integer.parseInt(arr[a][1]);
        }
        System.out.println(sum);
    }
}