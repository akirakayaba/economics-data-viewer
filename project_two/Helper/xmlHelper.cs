using System.Xml;
using System.Xml.XPath;

namespace project_two.Helper
{
    public class xmlHelper
    {
        private XmlDocument document;
        private XPathNavigator navigator;
        private const string SETTINGS_FILE = "settings.xml";

        public xmlHelper()
        {
            document = new XmlDocument();
            document.Load("global_economies.xml");
            navigator = document.CreateNavigator()!;
            LoadYearSettings();
        }
        private string EscapeXPathString(string input)
        {
            if (input.Contains("'"))
            {
                var parts = input.Split('\'');
                var result = "concat(";
                for (int i = 0; i < parts.Length; i++)
                {
                    if (i > 0)
                        result += ", \"'\", ";
                    result += $"'{parts[i]}'";
                }
                result += ")";
                return result;
            }
            else
            {
                return $"'{input}'";
            }
        }

        public List<string> GetAllRegions()
        {
            List<string> regions = new List<string>();
            XPathNodeIterator regionNodes = navigator.Select("//region/@rname");

            while (regionNodes.MoveNext())
            {
                regions.Add(regionNodes.Current!.Value);
            }

            return regions;
        }

        public List<string> GetAllMetrics()
        {
            List<string> metrics = new List<string>();

            XPathNodeIterator inflationNodes = navigator.Select("//labels/inflation/@*");
            while (inflationNodes.MoveNext())
            {
                metrics.Add(inflationNodes.Current!.Value);
            }

            XPathNodeIterator interestNodes = navigator.Select("//labels/interest/@*");
            while (interestNodes.MoveNext())
            {
                metrics.Add(interestNodes.Current!.Value);
            }

            XPathNodeIterator unemploymentNodes = navigator.Select("//labels/unemployment/@*");
            while (unemploymentNodes.MoveNext())
            {
                metrics.Add(unemploymentNodes.Current!.Value);
            }

            return metrics;
        }

        public List<string> GetMetricDescriptions()
        {
            List<string> descriptions = new List<string>();

            XPathNodeIterator inflationNodes = navigator.Select("//labels/inflation/@*");
            while (inflationNodes.MoveNext())
            {
                descriptions.Add(inflationNodes.Current!.Value);
            }

            XPathNodeIterator interestNodes = navigator.Select("//labels/interest/@*");
            while (interestNodes.MoveNext())
            {
                descriptions.Add(interestNodes.Current!.Value);
            }

            XPathNodeIterator unemploymentNodes = navigator.Select("//labels/unemployment/@*");
            while (unemploymentNodes.MoveNext())
            {
                descriptions.Add(unemploymentNodes.Current!.Value);
            }

            return descriptions;
        }

        public Dictionary<string, Dictionary<int, string>> GetRegionalData(int regionIndex, int startYear, int endYear)
        {
            var result = new Dictionary<string, Dictionary<int, string>>();
            var regions = GetAllRegions();

            if (regionIndex < 0 || regionIndex >= regions.Count)
                return result;

            string regionName = regions[regionIndex];

            string escapedRegionName = EscapeXPathString(regionName);
            XPathNodeIterator regionNode = navigator.Select($"//region[@rname={escapedRegionName}]");
            if (!regionNode.MoveNext())
                return result;

            var regionNavigator = regionNode.Current;

            var metrics = new Dictionary<string, string>
    {
        { "Inflation CPI", "inflation/@consumer_prices_percent" },
        { "Inflation GDP", "inflation/@gdp_deflator_percent" },
        { "Real Interest %", "interest_rates/@real" },
        { "Lending Interest %", "interest_rates/@lending" },
        { "Deposit Interest %", "interest_rates/@deposit" },
        { "Unemployment NTL %", "unemployment_rates/@national_estimate" },
        { "Unemployment IPO %", "unemployment_rates/@modeled_ILO_estimate" }
    };

            foreach (var metric in metrics)
            {
                result[metric.Key] = new Dictionary<int, string>();

                for (int year = startYear; year <= endYear; year++)
                {
                    XPathNodeIterator yearNode = regionNavigator!.Select($"year[@yid='{year}']/{metric.Value}");
                    if (yearNode.MoveNext())
                    {
                        string value = yearNode.Current!.Value;
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (double.TryParse(value, out double numValue))
                            {
                                result[metric.Key][year] = numValue.ToString("F2");
                            }
                            else
                            {
                                result[metric.Key][year] = "-";
                            }
                        }
                        else
                        {
                            result[metric.Key][year] = "-";
                        }
                    }
                    else
                    {
                        result[metric.Key][year] = "-";
                    }
                }
            }

            return result;
        }

        public Dictionary<string, Dictionary<int, string>> GetMetricData(int metricIndex, int startYear, int endYear)
        {
            var result = new Dictionary<string, Dictionary<int, string>>();
            var metrics = GetAllMetrics();

            if (metricIndex < 0 || metricIndex >= metrics.Count)
                return result;

            string selectedMetric = metrics[metricIndex];

            var metricPaths = new Dictionary<string, string>
    {
        { "Inflation CPI", "inflation/@consumer_prices_percent" },
        { "Inflation GDP", "inflation/@gdp_deflator_percent" },
        { "Real Interest %", "interest_rates/@real" },
        { "Lending Interest %", "interest_rates/@lending" },
        { "Deposit Interest %", "interest_rates/@deposit" },
        { "Unemployment NTL %", "unemployment_rates/@national_estimate" },
        { "Unemployment IPO %", "unemployment_rates/@modeled_ILO_estimate" }
    };

            if (!metricPaths.ContainsKey(selectedMetric))
                return result;

            string metricPath = metricPaths[selectedMetric];
            var regions = GetAllRegions();

            foreach (string regionName in regions)
            {
                result[regionName] = new Dictionary<int, string>();

                for (int year = startYear; year <= endYear; year++)
                {
                    string escapedRegionName = EscapeXPathString(regionName);
                    XPathNodeIterator dataNode = navigator.Select($"//region[@rname={escapedRegionName}]/year[@yid='{year}']/{metricPath}");
                    if (dataNode.MoveNext())
                    {
                        string value = dataNode.Current!.Value;
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (double.TryParse(value, out double numValue))
                            {
                                result[regionName][year] = numValue.ToString("F2");
                            }
                            else
                            {
                                result[regionName][year] = "-";
                            }
                        }
                        else
                        {
                            result[regionName][year] = "-";
                        }
                    }
                    else
                    {
                        result[regionName][year] = "-";
                    }
                }
            }

            return result;
        }

        public void SaveYearSettings(int startYear, int endYear)
        {
            try
            {
                XmlDocument settingsDoc = new XmlDocument();

                XmlDeclaration xmlDeclaration = settingsDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                settingsDoc.InsertBefore(xmlDeclaration, settingsDoc.DocumentElement);

                XmlElement root = settingsDoc.CreateElement("settings");
                settingsDoc.AppendChild(root);

                XmlElement startYearElement = settingsDoc.CreateElement("startYear");
                startYearElement.InnerText = startYear.ToString();
                root.AppendChild(startYearElement);

                XmlElement endYearElement = settingsDoc.CreateElement("endYear");
                endYearElement.InnerText = endYear.ToString();
                root.AppendChild(endYearElement);

                settingsDoc.Save(SETTINGS_FILE);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }


        private void LoadYearSettings()
        {
            try
            {
                if (File.Exists(SETTINGS_FILE))
                {
                    XmlDocument settingsDoc = new XmlDocument();
                    settingsDoc.Load(SETTINGS_FILE);

                    XmlNode startYearNode = settingsDoc.SelectSingleNode("//startYear")!;
                    XmlNode endYearNode = settingsDoc.SelectSingleNode("//endYear")!;

                    if (startYearNode != null && endYearNode != null)
                    {
                        if (int.TryParse(startYearNode.InnerText, out int startYear) &&
                            int.TryParse(endYearNode.InnerText, out int endYear))
                        {
                            SelectionHelper.starting_year = startYear;
                            SelectionHelper.ending_year = endYear;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
                SelectionHelper.starting_year = 2017;
                SelectionHelper.ending_year = 2021;
            }
        }
    }
}