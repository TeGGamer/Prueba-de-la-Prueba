import { Outlet, Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { LogOut } from 'lucide-react';

export const Layout = () => {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <div className="min-h-screen bg-gray-100">
            <nav className="bg-white shadow-md">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                    <div className="flex justify-between h-16">
                        <div className="flex">
                            <Link to="/" className="flex-shrink-0 flex items-center">
                                <span className="text-xl font-bold text-indigo-600">TalentoPlus</span>
                            </Link>
                        </div>
                        <div className="flex items-center">
                            {user && (
                                <>
                                    <span className="text-gray-700 mr-4">Hola, {user.unique_name}</span>
                                    <button
                                        onClick={handleLogout}
                                        className="flex items-center text-gray-500 hover:text-red-600"
                                    >
                                        <LogOut className="h-5 w-5 mr-1" />
                                        Salir
                                    </button>
                                </>
                            )}
                        </div>
                    </div>
                </div>
            </nav>
            <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
                <Outlet />
            </main>
        </div>
    );
};
