// This work is licensed under the terms of the MIT license.
// For a copy, see <https://opensource.org/licenses/MIT>.

using System.Net.Http.Headers;

using GuestLineSDK;
using GuestLineSDK.Api;
using GuestLineSDK.Ari;

using Microsoft.Extensions.Configuration;

var settings = GetSettings();
var http = CreateHttpClient();
var api = new GuestLineApiClient(http, settings);

var prop = await api.Service.GetPropertyAsync("13101");

//var ari = await api.Service.GetAriAsync(new GuestLineAriRequest(
//	PropertyId: "13101",
//	RoomId: "1310110STANDARD",
//	RateId: "1310128478",
//	AriAction: AriAction.FullYear
//	//Start: new(2026, 06, 01),
//	//End: new(2026, 06, 10)
//));

var res = new ReservationRequest(
	DateTime.UtcNow,
	"X12347",
	0,
	"Hotel Collect",
	800.0m,
	Math.Round(800.0m / 6),
	prop.Data!.CurrencyCode!,
	"Confirm",
	new ReservationCustomer
	{
		FirstName = "Matthew",
		LastName = "Abbott"
	},
	[
		new ReservationRoom(
			new(2026, 06, 15),
			new(2026, 06, 16),
			"1310110STANDARD",
			[
				new ReservationRate(
					new(2026, 06, 15),
					"1310128478",
					800.0m)
			],
			"Matthew",
			"Abbott",
			"Test Order",
			800.0m,
			1,
			0)
	],
	"SpaSeekers");

//var reservationResult = await api.Reservation.ProcessReservationAsync(
//	new GuestLineReservationRequest(
//		"12992",
//		[res]));

//var cancellation = res.AsCancellation(DateTime.UtcNow);

//var cancellationResult = await api.Reservation.ProcessReservationAsync(
//	new GuestLineReservationRequest(
//		"12992",
//		[cancellation]));


//string json = GetARIUpdate();

//var updateRef = AriUpdateRef.FromJsonString(json);
//var update = AriUpdate.FromJsonString(json);
Console.ReadKey();

GuestLineSettings GetSettings()
{
	var configuration = new ConfigurationBuilder()
		.AddJsonFile("./appsettings.json", optional: false)
		.AddJsonFile("./appsettings.env.json", optional: true)
		.Build();

	GuestLineSettings settings = new();
	configuration.GetSection(GuestLineSettings.ConfigurationSection).Bind(settings);

	settings.Validate();

	return settings;
}

HttpClient CreateHttpClient()
{
	var http = new HttpClient();

	http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

	return http;
}
