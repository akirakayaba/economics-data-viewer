/**
 *Name: Rahul Krishna Vihar Anilkumar
 *date: 31/JUL/25
 *purpose: application that uses the XML file  global_economies.xml  for data storage and generates parameterized reports based on user inputs. 
 *         The XML file contains economic data (inflation, interest rates, unemployment) for countries and regions around the globe for all years from 1970 up to 2021. 
 *         The data are from https://www.kaggle.com/datasets/prasertk/inflation-interest-and-unemployment-rate?resource=download.
 */
using project_two.Helper;
using System.Xml;
using System.Xml.XPath;
using static project_two.Helper.SelectionHelper;

namespace project_two
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Global Economic Data");
            Console.WriteLine("====================");

            try
            {
                xmlHelper xml = new();

                char selection;
                while (true)
                {
                    selection = GetUserSelections();

                    if (selection == 'X')
                    {
                        Console.WriteLine("All done!");
                        break;
                    }
                    else if (selection == 'Y')
                    {
                        getStartingYear();
                        getEndingYear();
                        // Save the year settings to XML
                        xml.SaveYearSettings(starting_year, ending_year);
                    }
                    else if (selection == 'R')
                    {
                        GenerateRegionalReport(xml);
                    }
                    else if (selection == 'M')
                    {
                        GenerateMetricReport(xml);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Selection");
                        continue;
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"File error: {ex.Message}");
            }
            catch (XmlException ex)
            {
                Console.WriteLine($"XML parsing error: {ex.Message}");
            }
            catch (XPathException ex)
            {
                Console.WriteLine($"XPath error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        static void GenerateRegionalReport(xmlHelper xml)
        {
            try
            {
                var regions = xml.GetAllRegions();

                if (regions.Count == 0)
                {
                    Console.WriteLine("No regions found in the data.");
                    return;
                }

                Console.WriteLine("Select a region by number as shown below...");
                Console.WriteLine();

                for (int i = 0; i < regions.Count; i++)
                {
                    Console.WriteLine($"{i + 1,3}. {regions[i]}");
                }
                Console.WriteLine();

                int regionChoice;
                while (true)
                {
                    Console.Write("Enter a region #: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out regionChoice))
                    {
                        if (regionChoice >= 1 && regionChoice <= regions.Count)
                        {
                            regionChoice--;
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"ERROR: Region number must be between 1 and {regions.Count}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                }

                var regionalData = xml.GetRegionalData(regionChoice, starting_year, ending_year);
                string selectedRegion = regions[regionChoice];

                Console.WriteLine();
                Console.WriteLine($"Economic Information for {selectedRegion}");
                Console.WriteLine(new string('-', Math.Min($"Economic Information for {selectedRegion}".Length, 100)));
                Console.WriteLine();

                Console.Write($"{"Economic Metric",25}");
                for (int year = starting_year; year <= ending_year; year++)
                {
                    Console.Write($"{year,9}");
                }
                Console.WriteLine();
                Console.WriteLine();

                foreach (var metric in regionalData)
                {
                    string metricName = metric.Key.Length > 24 ? metric.Key.Substring(0, 21) + "..." : metric.Key;
                    Console.Write($"{metricName,25}");

                    for (int year = starting_year; year <= ending_year; year++)
                    {
                        string value = metric.Value.ContainsKey(year) ? metric.Value[year] : "-";
                        Console.Write($"{value,9}");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating regional report: {ex.Message}");
            }
        }

        static void GenerateMetricReport(xmlHelper xml)
        {
            try
            {
                var metrics = xml.GetAllMetrics();

                if (metrics.Count == 0)
                {
                    Console.WriteLine("No metrics found in the data.");
                    return;
                }

                Console.WriteLine("Select a metric by number as shown below...");

                for (int i = 0; i < metrics.Count; i++)
                {
                    Console.WriteLine($"{i + 1,3}. {metrics[i]}");
                }
                Console.WriteLine();

                int metricChoice;
                while (true)
                {
                    Console.Write("Enter a metric #: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out metricChoice))
                    {
                        if (metricChoice >= 1 && metricChoice <= metrics.Count)
                        {
                            metricChoice--;
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"ERROR: Metric number must be between 1 and {metrics.Count}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                }

                var metricData = xml.GetMetricData(metricChoice, starting_year, ending_year);
                string selectedMetric = metrics[metricChoice];

                Console.WriteLine();
                Console.WriteLine($"{selectedMetric} By Region");
                Console.WriteLine(new string('-', Math.Min($"{selectedMetric} By Region".Length, 100)));
                Console.WriteLine();

                const int regionColumnWidth = 50;
                Console.Write($"{"Region",regionColumnWidth}");

                for (int year = starting_year; year <= ending_year; year++)
                {
                    Console.Write($"{year,9}");
                }
                Console.WriteLine();
                Console.WriteLine();

                foreach (var region in metricData)
                {
                    string regionName = region.Key.Length > regionColumnWidth - 1 ?
                                       region.Key.Substring(0, regionColumnWidth - 4) + "..." :
                                       region.Key;
                    Console.Write($"{regionName,regionColumnWidth}");

                    for (int year = starting_year; year <= ending_year; year++)
                    {
                        string value = region.Value.ContainsKey(year) ? region.Value[year] : "-";
                        Console.Write($"{value,9}");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating metric report: {ex.Message}");
            }
        }
    }
}