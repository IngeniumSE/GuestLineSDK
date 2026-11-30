// This work is licensed under the terms of the MIT license.
// For a copy, see <https://opensource.org/licenses/MIT>.

namespace GuestLineSDK.Tests;

using GuestLineSDK.Ari;
using Xunit;

/// <summary>
/// Provides tests for deserializing GuestLine ARI update payloads.
/// </summary>
public class AriUpdateDeserializationTests
{
	[Fact]
	public void FromJsonString_Treats_Empty_Minstay_As_Null()
	{
		string json = """
			{
				"currency": "GBP",
				"data": [
					{
						"amountAfterTax": { "Rate": "649", "extraadult": "0", "extrachild": "0" },
						"cta": "N",
						"ctd": "N",
						"date": "2027-11-21",
						"inventory": "0",
						"minstay": "",
						"stopsell": "N"
					}
				]
			}
			""";

		AriUpdate? update = AriUpdate.FromJsonString(json);

		Assert.NotNull(update);
		Assert.NotNull(update!.Data);
		Assert.Single(update.Data);
		AriUpdateData row = update.Data[0];
		Assert.Null(row.MinStay);
		Assert.Null(row.MaxStay);
		Assert.Equal(0, row.Inventory);
		Assert.False(row.StopSell);
		Assert.False(row.ClosedToArrival);
		Assert.False(row.ClosedToDeparture);
		Assert.Equal(new DateTime(2027, 11, 21), row.Date);
		Assert.Equal(649m, row.AmountAfterTax!.Rate);
		Assert.Equal(0m, row.AmountAfterTax.ExtraAdultRate);
		Assert.Equal(0m, row.AmountAfterTax.ExtraChildRate);
		Assert.Null(row.AmountBeforeTax);
	}

	[Fact]
	public void FromJsonString_Reads_Numeric_Strings_And_Occupancy_Prices()
	{
		string json = """
			{
				"currency": "GBP",
				"data": [
					{
						"amountAfterTax": {
							"Rate": "298.0",
							"obp": { "person1": "214.0", "person2": "298.0" }
						},
						"amountBeforeTax": {
							"Rate": "298.0",
							"obp": { "person1": "214.0", "person2": "298.0" }
						},
						"date": "2026-11-30",
						"inventory": "5",
						"maxstay": "3",
						"minstay": "3",
						"stopsell": "N"
					}
				]
			}
			""";

		AriUpdate? update = AriUpdate.FromJsonString(json);

		Assert.NotNull(update);
		AriUpdateData row = update!.Data![0];
		Assert.Equal(3, row.MinStay);
		Assert.Equal(3, row.MaxStay);
		Assert.Equal(5, row.Inventory);
		Assert.False(row.StopSell);
		Assert.Equal(298m, row.AmountAfterTax!.Rate);
		Assert.Equal(214m, row.AmountAfterTax.OccupancyBasedPricing![1]);
		Assert.Equal(298m, row.AmountAfterTax.OccupancyBasedPricing[2]);
	}

	[Fact]
	public void FromJsonString_Treats_Empty_Occupancy_Price_As_Null()
	{
		string json = """
			{
				"data": [
					{
						"amountAfterTax": {
							"Rate": "100.0",
							"obp": { "person1": "", "person2": "200.0" }
						},
						"date": "2026-12-01",
						"inventory": "1",
						"minstay": "1",
						"stopsell": "N"
					}
				]
			}
			""";

		AriUpdate? update = AriUpdate.FromJsonString(json);

		Assert.NotNull(update);
		var pricing = update!.Data![0].AmountAfterTax!.OccupancyBasedPricing!;
		Assert.Null(pricing[1]);
		Assert.Equal(200m, pricing[2]);
	}

	[Fact]
	public void FromJsonString_Reads_Attached_GuestLine_Payload()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "ari-update-empty-minstay.json");
		string json = File.ReadAllText(path);

		AriUpdate? update = AriUpdate.FromJsonString(json);

		Assert.NotNull(update);
		Assert.Equal("GBP", update!.Currency);
		Assert.Equal("12942", update.PropertyId);
		Assert.Equal("1294222674", update.RateId);
		Assert.Equal("1294216CLASSICSUPERKING", update.RoomId);
		Assert.Equal("84F711A2-90FD-4DD1-8EAD-404EAA04E37D", update.TrackingId);
		Assert.NotNull(update.Data);
		Assert.Equal(365, update.Data!.Length);

		AriUpdateData[] emptyMinStay = update.Data
			.Where(row => row.MinStay is null)
			.ToArray();

		Assert.Equal(9, emptyMinStay.Length);
		Assert.Equal(new DateTime(2027, 11, 21), emptyMinStay[0].Date);
		Assert.Equal(new DateTime(2027, 11, 29), emptyMinStay[^1].Date);
		Assert.All(emptyMinStay, row =>
		{
			Assert.Null(row.MinStay);
			Assert.Null(row.MaxStay);
			Assert.Null(row.AmountBeforeTax);
			Assert.Equal(0, row.Inventory);
			Assert.False(row.StopSell);
			Assert.NotNull(row.AmountAfterTax);
			Assert.NotNull(row.AmountAfterTax!.Rate);
			Assert.Null(row.AmountAfterTax.OccupancyBasedPricing);
		});

		AriUpdateData first = update.Data[0];
		Assert.Equal(new DateTime(2026, 11, 30), first.Date);
		Assert.Equal(3, first.MinStay);
		Assert.Equal(3, first.MaxStay);
		Assert.Equal(5, first.Inventory);
		Assert.Equal(298m, first.AmountAfterTax!.Rate);
		Assert.Equal(214m, first.AmountAfterTax.OccupancyBasedPricing![1]);
		Assert.Equal(298m, first.AmountAfterTax.OccupancyBasedPricing[2]);

		int stopSellCount = update.Data.Count(row => row.StopSell);
		Assert.Equal(18, stopSellCount);
	}
}
