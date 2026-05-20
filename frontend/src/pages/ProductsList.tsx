import { useState, useEffect } from "react";
import { useQuery } from "@tanstack/react-query";
import { productsApi, healthApi } from "../api";
import type { Product } from "../types";

export default function ProductsList() {
  const [selectedColour, setSelectedColour] = useState("");
  const [colours, setColours] = useState<string[]>([]);

  const { data: health } = useQuery({
    queryKey: ["health"],
    queryFn: healthApi.check,
    refetchInterval: 30000,
  });

  const { data: products, isLoading } = useQuery({
    queryKey: ["products", selectedColour],
    queryFn: () => (selectedColour ? productsApi.getByColour(selectedColour) : productsApi.getAll()),
  });

  useEffect(() => {
    if (products && products.length > 0) {
      const uniqueColours = Array.from(new Set(products.map((p) => p.colour)));
      setColours(uniqueColours);
    }
  }, [products]);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-16">
        <div className="text-on-surface-variant">Loading products...</div>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="flex justify-between items-center">
        <h1 className="font-display text-4xl text-on-surface">Products Catalog</h1>
        <div className="flex items-center space-x-2">
          <span className="text-sm text-on-surface-variant uppercase tracking-wider">Status:</span>
          <span
            className={`px-3 py-1 text-xs rounded-full ${
              health?.status === "Healthy"
                ? "bg-secondary-container text-on-secondary-container"
                : "bg-tertiary-container text-on-tertiary-container"
            }`}
          >
            {health?.status || "Unknown"}
          </span>
        </div>
      </div>

      {/* Filter */}
      <div className="bg-surface-container-low rounded-lg p-4 border border-outline-variant border-opacity-15">
        <label htmlFor="colour-filter" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
          Filter by Colour
        </label>
        <select
          id="colour-filter"
          value={selectedColour}
          onChange={(e) => setSelectedColour(e.target.value)}
          className="border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-1 text-on-surface"
        >
          <option value="">All Colours</option>
          {colours.map((colour) => (
            <option key={colour} value={colour}>
              {colour}
            </option>
          ))}
        </select>
      </div>

      {/* Products Grid */}
      {products && products.length > 0 ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {products.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      ) : (
        <div className="text-center py-16 bg-surface-container-low rounded-lg">
          <p className="text-on-surface-variant">No products found.</p>
        </div>
      )}
    </div>
  );
}

function ProductCard({ product }: { product: Product }) {
  return (
    <div className="bg-surface-container-lowest rounded-lg p-5 shadow-prestige hover:shadow-lg transition-shadow border border-outline-variant border-opacity-15">
      <h3 className="font-display font-bold text-lg text-on-surface mb-2">{product.name}</h3>
      <p className="text-on-surface-variant text-sm mb-4 line-clamp-2">{product.description}</p>
      <div className="space-y-2">
        <p className="font-display text-2xl font-bold text-primary">${product.price.toFixed(2)}</p>
        <div className="flex items-center justify-between">
          <span className="px-3 py-1 text-xs bg-secondary-container text-on-secondary-container rounded-full">
            {product.colour}
          </span>
          <span className="text-sm text-on-surface-variant">Stock: {product.stockQuantity}</span>
        </div>
      </div>
    </div>
  );
}