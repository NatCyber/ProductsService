import { useState } from "react";
import { authApi } from "../api";

export default function Login({ onLogin }: { onLogin: () => void }) {
  const [email, setEmail] = useState("admin@products.com");
  const [password, setPassword] = useState("Admin123!");
  const [error, setError] = useState("");

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    try {
      const response = await authApi.login({ email, password });
      localStorage.setItem("token", response.token);
      onLogin();
    } catch {
      setError("Invalid credentials. Please try again.");
    }
  };

  return (
    <div className="max-w-md mx-auto mt-16">
      <div className="bg-surface-container-lowest rounded-lg p-8 shadow-prestige border border-outline-variant">
        <h1 className="text-2xl font-bold text-on-surface mb-6" style={{ fontFamily: "var(--font-display)" }}>
          Sign In
        </h1>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label htmlFor="email" className="block text-sm font-medium text-on-surface-variant mb-1 uppercase tracking-wider">
              Email
            </label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
            />
          </div>
          <div>
            <label htmlFor="password" className="block text-sm font-medium text-on-surface-variant mb-1 uppercase tracking-wider">
              Password
            </label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              className="w-full border-b-2 border-outline outline-none focus:border-primary bg-transparent px-2 py-2 text-on-surface"
            />
          </div>
          {error && (
            <p className="text-on-tertiary-container bg-tertiary-container px-3 py-2 rounded text-sm">{error}</p>
          )}
          <button
            type="submit"
            className="w-full bg-primary text-on-primary py-3 px-4 rounded-md hover:opacity-90 transition-opacity"
          >
            Sign In
          </button>
        </form>
      </div>
    </div>
  );
}
