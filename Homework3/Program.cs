using System.Net.Http.Headers;

namespace Homework3
{
	internal class Program
	{

		class MoreSignThanNumber : Exception
		{
			public MoreSignThanNumber() : base("There are more signs than numbers")
			{

			}

		}

		class IncorrectSymbol : Exception
		{
			public char symbol { get; private set; }

			public IncorrectSymbol(char character)
			{
				symbol = character;
			}
		}
		static void DrawSquare(int square_side, char symbol)
		{
			for (int i = 0; i < square_side; i++) {
				for (int j = 0; j < square_side; j++)
				{
					Console.Write("{0} ", symbol);
				}
				Console.WriteLine();
			}
		}

		static bool PalindromeNumbDetector(int numb)
		{
			if (numb % 10 == numb)
			{
				return true;
			}

			double digit = 1;

			int ten = 10;

			for (;numb % ten != numb;)
			{
				digit++;
				ten *= 10;
			}
			int integer_digit = Convert.ToInt32(digit / 2);

			if (integer_digit * 2 == digit)
			{
				int tens = 1;
				for (int i = 0; i < digit; i++)
				{
					tens *= 10;
				}
				double first_half = 0;
				int delay = 0;
				for (int j = 0; j < integer_digit; j++)
				{
					double number = (numb % tens) / (tens / 10);
					tens /= 10;
					number *= 0.1;
					for (int i = 0; i < integer_digit - delay; i++)
					{
						number *= 10;
					}
					first_half += number;
					delay++;
				}
				double second_half = 0;
				delay = 0;
				for (int j = 0; j < integer_digit; j++)
				{

					double number = (numb % tens) / (tens / 10);
					tens /= 10;
					number *= 0.1;
					for (int i = 0; i < delay + 1; i++)
					{
						number *= 10;
					}
					second_half += number;
					delay++;
				}

				if (first_half == second_half)
				{
					return true;
				}
				else
				{
					return false;
				}
			}
			else
			{
				if (integer_digit * 2 > digit)
				{
					integer_digit--;
				}
				int tens = 1;
				for (int i = 0; i < digit; i++)
				{
					tens *= 10;
				}

				double first_half = 0;
				int delay = 0;
				for (int j = 0; j < integer_digit; j++)
				{
					double number = (numb % tens) / (tens / 10);
					tens /= 10;
					number *= 0.1;
					for (int i = 0; i < integer_digit - delay; i++)
					{
						number *= 10;
					}
					first_half += number;
					delay++;
				}
				tens /= 10;
				double second_half = 0;
				delay = 0;
				for (int j = 0; j < integer_digit; j++)
				{

					double number = (numb % tens) / (tens / 10);
					tens /= 10;
					number *= 0.1;
					for (int i = 0; i < delay + 1; i++)
					{
						number *= 10;
					}
					second_half += number;
					delay++;
				}
				if (first_half == second_half)
				{
					return true;
				}
				else
				{
					return false;
				}
			}
		}

		static void ArrayFilter(int[] og_arr, int[] filter)
		{
			int[] arr = new int[og_arr.Length];
			int delay = 0;

			for (int i = 0; i < og_arr.Length; i++)
			{
				bool same = false;

				for (int j = 0; j < filter.Length; j++)
				{
					if (og_arr[i] == filter[j])
					{
						same = true; break;
					}

				}

				if (!same)
				{
					arr[i - delay] = og_arr[i];
				}
				else
				{
					delay++;
				}
			}

			for (int i = 0; i < arr.Length; i++)
			{
				og_arr[i] = arr[i];
				if (arr[i] == 0)
				{
					og_arr[i] = -1;
				}
			}
		}

		static int StringEquationSolve(string s)
		{
			bool numbers = true;

			int[] number;

			int result = 0;

			int number_size = 0;

			char sign = '9';

			char[] signs;

			int char_size = 0;

			for (int i = 0; i <  s.Length; i++)
			{
				if (s[i] >= '0' && s[i] <= '9' && numbers)
				{
					number_size++;
					numbers = false;
					continue;
				}
				else if (s[i] == '+' || s[i] == '-' || s[i] == '*' || s[i] == '/')
				{
					char_size++;
				}
				else if (numbers)
				{
					throw new IncorrectSymbol(s[i]);
				}
					numbers = true;
			}

			if(char_size>=number_size)
				{
					throw new MoreSignThanNumber();
				}

			number = new int[number_size];

			signs = new char[char_size];

			int index_int = -1;

			int char_index = 0;

			bool no_number = false;

			for (int i = 0; i < s.Length; i++)
			{
				if (!no_number)
				{
					index_int++;
					no_number = true;
				}
				if (s[i] >= '0' && s[i] <= '9')
				{
					number[index_int] += s[i] - 48;
					if (i + 1 != s.Length)
					{
						if (s[i + 1] >= '0' && s[i + 1] <= '9')
						{
							number[index_int] *= 10;
						}
					}
					no_number = true;
					continue;
				}
				else if (s[i] == '+' || s[i] == '-' || s[i] == '*' || s[i] == '/')
				{
					signs[char_index] = s[i];
					char_index++;
				}
				no_number = false;
			}

			result = number[0];

			for (int i = 0; i < char_size; i++)
			{
				if (signs[i] == '+')
				{
					result += number[i + 1];
				}
				else if (signs[i] == '*')
				{
					result *= number[i + 1];
				}
				else if (signs[i] == '/')
				{
					result /= number[i + 1];
				}
				else if (signs[i] == '-')
				{
					result -= number[i + 1];
				}
			}

			return result;
		}

		static int StringToInt(string s)
		{
			for (int i = 0; i < s.Length; i++) {
				if (Convert.ToInt32(s[i]) < 48 || Convert.ToInt32(s[i]) > 57)
				{ 
					throw new IncorrectSymbol(s[i]);
				}
			}

			int number = 0;

			for(int i = 0; i < s.Length; i++)
			{
				number *= 10;

				number += s[i] - 48;
			}
			return number;
			
		}
			static void Main(string[] args)
		{
			Random rnd = new();

			Console.WriteLine("Enter the length of a side in the square: ");

			int length = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine("Enter the symbol the square should be drawn with: ");

			char symbol = Convert.ToChar(Console.ReadLine());

			DrawSquare(length, symbol);

			Console.WriteLine("Enter a number to check if it is a palindrome: ");

			int palindrome = Convert.ToInt32(Console.ReadLine());

			bool digits = PalindromeNumbDetector(palindrome);

			Console.WriteLine($"{palindrome} is a palindrome: {digits}");

			int[] array = new int[10];

			for (int i = 0; i < array.Length; i++)
			{
				array[i] = rnd.Next(0, 21);
				Console.Write("{0} ", array[i]);
			}
			Console.WriteLine();
			Console.WriteLine();

			int[] filter = new int[3];

			for (int i = 0; i < filter.Length; i++)
			{
				filter[i] = array[rnd.Next(0, array.Length)];
				Console.Write($"{filter[i]} ");
			}
			Console.WriteLine();
			Console.WriteLine();

			ArrayFilter(array, filter);

			for (int i = 0; i < array.Length; i++)
			{
				Console.Write("{0} ", array[i]);
			}

			Console.WriteLine("Enter an equation: ");

			string equation = Console.ReadLine();

			try
			{
				int answer = StringEquationSolve(equation);

				Console.WriteLine($"\"{equation}\" is equal to {answer}");
			}
			catch (MoreSignThanNumber ex)
			{
				Console.WriteLine(ex.Message);
			}
			catch (IncorrectSymbol symb)
			{
				Console.WriteLine("WRONG SYMBOL IN STRING: {0}", symb.symbol);

            }

			Console.WriteLine("Enter a full number: ");
			string n = Console.ReadLine();
			int strint = 0;
			try
			{

                strint = StringToInt(n);
			}
			catch (IncorrectSymbol inc)
			{
				Console.WriteLine("WRONG SYMBOL IN STRING: {0}", inc.symbol);
			}
			finally
			{
				Console.WriteLine(strint);
			}

		}
	}
}
