import { useState } from "react";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { productsApi } from "../api";
import type { CreateProductDto } from "../types";
import { useNavigate } from "react-router-dom";

export default function CreateProduct() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [form, setForm] = useState<CreateProductDto>({
    name: "",
    description: "",
    price: 0,
    colour: "",
    stockQuantity: 0,
  });

  const mutation = useMutation({
    mutationFn: productsApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["products"] });
      navigate("/");
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    mutation.mutate(form);
  };

  return (
    <div className="max-w-2xl mx-auto">
      <div className="mb-8">
        <h1 className="font-display text-4xl text-on-surface mb-2">Create Product</h1>
        <p className="text-on-surface-variant">Add a new product to the catalog</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-surface-container-low rounded-lg p-6 border border-outline-variant border-opacity-15 space-y-4">
          <div>
            <label htmlFor="name" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
              Name
            </label>
            <input
              id="name"
              type="text"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
              placeholder="Enter product name"
              className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
            />
          </div>

          <div>
            <label htmlFor="description" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
              Description
            </label>
            <textarea
              id="description"
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              rows={3}
              placeholder="Enter product description"
              className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface resize-none"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label htmlFor="price" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
                Price ($)
              </label>
              <input
                id="price"
                type="number"
                step="0.01"
                min="0"
                value={form.price}
                onChange={(e) => setForm({ ...form, price: parseFloat(e.target.value) || 0 })}
                required
                placeholder="0.00"
                className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
              />
            </div>
            <div>
              <label htmlFor="stockQuantity" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
                Stock Quantity
              </label>
              <input
                id="stockQuantity"
                type="number"
                min="0"
                value={form.stockQuantity}
                onChange={(e) => setForm({ ...form, stockQuantity: parseInt(e.target.value) || 0 })}
                required
                placeholder="0"
                className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
              />
            </div>
          </div>

          <div>
            <label htmlFor="colour" className="block text-sm font-medium text-on-surface-variant mb-2 uppercase tracking-wider">
              Colour
            </label>
            <input
              id="colour"
              type="text"
              value={form.colour}
              onChange={(e) => setForm({ ...form, colour: e.target.value })}
              required
              placeholder="Enter colour"
              className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
            />
          </div>
        </div>

        {mutation.isError && (
          <div className="text-on-tertiary-container bg-tertiary-container px-4 py-2 rounded">
            Error creating product. Please try again.
          </div>
        )}

        <button
          type="submit"
          disabled={mutation.isPending}
          className="w-full bg-primary text-on-primary py-3 px-4 rounded-md hover:opacity-90 disabled:opacity-50 transition-opacity"
        >
          {mutation.isPending ? "Creating..." : "Create Product"}
        </button>
      </form>
    </div>
  );
}