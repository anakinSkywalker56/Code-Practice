import java.util.Scanner;

public class NumberToWords {
    private static final String[] belowTwenty = {
            "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
            "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
    };

    private static final String[] tens = {
            "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };
    /////////////////////////////////////////// MAIN
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.print("Input: ");
        int number = sc.nextInt();
        String words = convertToWords(number);
        System.out.println("Output: " + words);
    }
    ////////////////////////////////////////////////

    public static String convertToWords(int number) {
        if(number == 0000) {
            return "zero";
        }
        if (number < 1000 || number > 9999) {
            return "Please enter a four-digit number.";
        }

        StringBuilder result = new StringBuilder();

        int thousands = number / 1000;
        result.append(belowTwenty[thousands]).append(" thousand");

        int hundreds = (number % 1000) / 100;
        if (hundreds > 0) {
            result.append(" ").append(belowTwenty[hundreds]).append(" hundred");
        }

        int tensAndOnes = number % 100;
        if (tensAndOnes > 0) {
            result.append(" ");
            if (tensAndOnes < 20) {
                result.append(belowTwenty[tensAndOnes]);
            } else {
                int tensPart = tensAndOnes / 10;
                int onesPart = tensAndOnes % 10;
                result.append(tens[tensPart]);
                if (onesPart > 0) {
                    result.append(" ").append(belowTwenty[onesPart]);
                }
            }
        }

        return result.toString();
    }
}