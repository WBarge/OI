using OI.Glue.Models.Jobs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OI.Business.Reports;

/// <summary>
/// Provides predefined report header sections.
/// </summary>
/// <remarks>Contains extensions for creating public and internal letterhead layouts.</remarks>
internal static class PredefinedSections
{
    extension(IContainer parentContainer)
    {
        /// <summary>
        /// Creates a public letterhead containing a company logo and contact information alongside the report name.
        /// Should be used for reports that are intended to be shared with external parties.
        /// </summary>
        /// <remarks>Uses a semi-transparent background over the company logo.</remarks>
        /// <param name="reportName">The name of the report to display in the letterhead.</param>
        /// <param name="companyProfile">The company profile that provides the logo and letterhead information.</param>
        internal void CreatePublicLetterHead(string reportName, ICompanyProfile? companyProfile)
        {
            parentContainer.AlignCenter()
                .ExtendHorizontal()
                .Layers(layers =>
                {
                    layers.Layer().Image(companyProfile!.LogoFile);
                    layers.Layer().Background(Color.FromHex("#F2FFFFFF")); //white at about 85% opacity.
                    layers.PrimaryLayer().Padding(20).Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem(4).PaddingTop(0).ScaleToFit().Text(text =>
                            {
                                text.Line(companyProfile!.CompanyName).FontColor(Colors.Blue.Darken4)
                                    .FontSize(18).Bold();
                                text.Line(companyProfile!.CompanyAddress).FontColor(Colors.Blue.Darken4)
                                    .FontSize(14);
                                text .Line(companyProfile!.CompanyCity + ", " + companyProfile!.CompanyState + " " +
                                          companyProfile!.CompanyZip)
                                    .FontColor(Colors.Blue.Darken4).FontSize(14);
                                text.Line($"Phone: {companyProfile!.CompanyPhone}")
                                    .FontColor(Colors.Blue.Darken4).FontSize(14);
                            });
                            row.RelativeItem(4).Text(reportName).FontColor(Colors.Blue.Darken4).FontSize(30)
                                .AlignRight();
                        });
                    });

                });
        }

        /// <summary>
        /// Creates a centered internal letterhead containing the company logo and report name.
        /// Should be used for reports that are intended for internal use only.
        /// </summary>
        /// <param name="reportName">The name of the report to display.</param>
        /// <param name="companyProfile">The company profile containing the logo.</param>
        internal void CreateInternalLetterHead(string reportName, ICompanyProfile? companyProfile)
        {
            parentContainer.AlignCenter()
                .ExtendHorizontal()
                .Layers(layers =>
                {
                    layers.Layer().AlignCenter().Image(companyProfile!.LogoFile).FitArea();
                    layers.Layer().Background(Color.FromHex("#D8FFFFFF")); 
                    layers.PrimaryLayer()
                        .Padding(20)
                        .AlignCenter()
                        .Text(reportName)
                        .FontColor(Colors.Blue.Darken4)
                        .Bold()
                        .FontSize(30);
                });
        }
    }
}