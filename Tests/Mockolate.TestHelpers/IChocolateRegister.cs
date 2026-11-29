using System;

namespace Mockolate.TestHelpers;

public interface IChocolateRegister
{
	bool? IsOpen { get; set; }
	int Balance { get; set; }

	int Charge(int price, int? quantity);

	int Refund(int amount, int? fee);

	int Refund(int amount, int? fee, bool toVoucher);

	void SetOpen(bool isOpen, Func<bool>? condition);
}
