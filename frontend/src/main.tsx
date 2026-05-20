import React, { useState } from "react";
import ReactDOM from "react-dom/client";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { BrowserRouter, Routes, Route, Link, NavLink, useNavigate } from "react-router-dom";
import App from "./App";
import ProductsList from "./pages/ProductsList";
import CreateProduct from "./pages/CreateProduct";
import Login from "./pages/Login";
import "./index.css";

const queryClient = new QueryClient();

function Navigation({ isAuthenticated, onLogout }: { isAuthenticated: boolean; onLogout: () => void }) {
  const navigate = useNavigate();

  const navLinkClass = ({ isActive }: { isActive: boolean }) =>
    `px-3 py-2 text-sm font-medium transition-colors ${
      isActive
        ? "text-primary border-b-2 border-primary"
        : "text-on-surface-variant hover:text-on-surface"
    }`;

  return (
    <nav className="bg-surface-container-lowest border-b border-outline-variant">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between h-16 items-center">
          <Link to="/" className="shrink-0 text-2xl font-bold text-on-surface" style={{ fontFamily: "var(--font-display)" }}>
            Products Service
          </Link>
          <div className="flex items-center space-x-2">
            {isAuthenticated ? (
              <>
                <NavLink to="/" className={navLinkClass} end>Products</NavLink>
                <NavLink to="/create" className={navLinkClass}>Create Product</NavLink>
                <button
                  onClick={() => { localStorage.removeItem("token"); onLogout(); navigate("/login"); }}
                  className="ml-4 px-3 py-2 text-sm font-medium text-on-surface-variant hover:text-on-surface transition-colors"
                >
                  Sign Out
                </button>
              </>
            ) : (
              <NavLink to="/login" className={navLinkClass}>Sign In</NavLink>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
}

function AppRoot() {
  const [isAuthenticated, setIsAuthenticated] = useState(!!localStorage.getItem("token"));

  return (
    <BrowserRouter>
      <Navigation isAuthenticated={isAuthenticated} onLogout={() => setIsAuthenticated(false)} />
      <main className="max-w-7xl mx-auto py-8 px-4 sm:px-6 lg:px-8">
        <Routes>
          <Route element={<App />}>
            <Route path="/login" element={<Login onLogin={() => setIsAuthenticated(true)} />} />
            <Route path="/" element={isAuthenticated ? <ProductsList /> : <Login onLogin={() => setIsAuthenticated(true)} />} />
            <Route path="/create" element={isAuthenticated ? <CreateProduct /> : <Login onLogin={() => setIsAuthenticated(true)} />} />
          </Route>
        </Routes>
      </main>
    </BrowserRouter>
  );
}

ReactDOM.createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <QueryClientProvider client={queryClient}>
      <AppRoot />
    </QueryClientProvider>
  </React.StrictMode>
);
