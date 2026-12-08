namespace WebApplication4.DTO;

public record ProductPageV2(IReadOnlyList<ProductListItemV2> Items, ProductPaginationV2 Pagination);

public record ProductPaginationV2(int Returned, int Total);

public record ProductListItemV2(
    ProductSummaryV2 Product, ProductPricingV2 Pricing, ProductAvailabilityV2 Availability);

public record ProductSummaryV2(int Id, string Name, ProductCategoryV2 Category);

public record ProductCategoryV2(int Id, string Name);

public record ProductPricingV2(decimal Amount);

public record ProductAvailabilityV2(bool InStock, int Quantity);
