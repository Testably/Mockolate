using System;

namespace Mockolate.TestHelpers;

public interface IChocolateShop
{
	string this[int shelf] { get; set; }
	string this[int shelf, int slot] { get; set; }
	string this[int aisle, int shelf, int slot] { get; set; }
	string? this[int? store, int? aisle, int? shelf, int? slot] { get; set; }
	string this[int region, int store, int aisle, int shelf, int slot] { get; set; }

	bool IsOpen { get; set; }

	void Order(int amount);
	void Order(DateTime? deliveryDate, double? weight);
	void Order(int? amount, double price, string? note);
	void Order(int amount, double price, string? note, ChocolateFlavor flavor, bool giftWrapped);
	bool IsInStock(int productId);

	string GetLabel(int productId);
	int Quote(int amount, double price, string? note, ChocolateFlavor flavor, bool giftWrapped);

	void TakeTicket(out int number);
	void ApplyDiscount(ref int price);
	bool Inspect(int batch, params bool[] checks);
	bool Sell(int amount, int discount = 0, string customer = "guest", ChocolateFlavor flavor = ChocolateFlavor.Dark);
}
