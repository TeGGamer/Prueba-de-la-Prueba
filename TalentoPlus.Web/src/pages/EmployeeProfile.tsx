import { useAuth } from '../context/AuthContext';
import { ChatInterface } from '../components/ChatInterface';
import api from '../services/api';
import { Download } from 'lucide-react';

export const EmployeeProfile = () => {
    const { user } = useAuth();

    const handleDownloadCv = async () => {
        try {
            const response = await api.get('/empleados/me/cv', { responseType: 'blob' });
            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `CV_${user?.sub}.pdf`);
            document.body.appendChild(link);
            link.click();
            link.remove();
        } catch (error) {
            console.error('Error downloading CV', error);
            alert('Error al descargar el CV');
        }
    };

    return (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Profile Info */}
            <div className="lg:col-span-1 space-y-6">
                <div className="bg-white p-6 rounded-lg shadow-md">
                    <div className="text-center mb-6">
                        <div className="h-24 w-24 bg-indigo-100 rounded-full flex items-center justify-center mx-auto mb-4 text-indigo-600 text-3xl font-bold">
                            {user?.unique_name?.charAt(0)}
                        </div>
                        <h2 className="text-xl font-bold text-gray-900">{user?.unique_name}</h2>
                        <p className="text-gray-500">{user?.role}</p>
                    </div>

                    <div className="border-t pt-4 space-y-2">
                        <div className="flex justify-between">
                            <span className="text-gray-500">Documento:</span>
                            <span className="font-medium">{user?.sub}</span>
                        </div>
                        <div className="flex justify-between">
                            <span className="text-gray-500">Email:</span>
                            <span className="font-medium">{user?.email}</span>
                        </div>
                    </div>

                    <div className="mt-6">
                        <button
                            onClick={handleDownloadCv}
                            className="w-full flex items-center justify-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-indigo-600 hover:bg-indigo-700"
                        >
                            <Download className="mr-2 h-4 w-4" />
                            Descargar Mi CV (PDF)
                        </button>
                    </div>
                </div>
            </div>

            {/* AI Chat */}
            <div className="lg:col-span-2">
                <ChatInterface />
            </div>
        </div>
    );
};
