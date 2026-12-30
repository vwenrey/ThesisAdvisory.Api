import React, { useEffect, useMemo, useState } from 'react';
import * as signalR from '@microsoft/signalr';

const API_BASE = 'http://localhost:5276';
const DEFAULT_ADVISOR_ID = 'c4d68621-ead0-4f9f-ae39-90db494df968';

export default function App() {
    const [token, setToken] = useState(() => localStorage.getItem('thesis_token') || '');
    const [userInfo, setUserInfo] = useState(() => {
        try {
            return JSON.parse(localStorage.getItem('thesis_user') || 'null');
        } catch {
            return null;
        }
    });

    const [authMode, setAuthMode] = useState('login'); // 'login' | 'register'
    const [fullName, setFullName] = useState('Öğrenci Ali Demir');
    const [role, setRole] = useState('Student');
    const [email, setEmail] = useState('advisor@thesis.edu');
    const [password, setPassword] = useState('Password123!');
    const [error, setError] = useState('');
    const [info, setInfo] = useState('');

    const [projects, setProjects] = useState([]);
    const [pageNumber, setPageNumber] = useState(1);
    const [pageSize] = useState(6);
    const [totalCount, setTotalCount] = useState(0);

    const [selectedProjectId, setSelectedProjectId] = useState(null);
    const [selectedProject, setSelectedProject] = useState(null);

    const [newTitle, setNewTitle] = useState('');
    const [newSummary, setNewSummary] = useState('');
    const [advisorId, setAdvisorId] = useState(userInfo?.userId || DEFAULT_ADVISOR_ID);
    const [milestoneTitle, setMilestoneTitle] = useState('');
    const [milestoneNotes, setMilestoneNotes] = useState('');
    const [reviewComment, setReviewComment] = useState('');
    const [reviewStatus, setReviewStatus] = useState('Approved');

    const [notifications, setNotifications] = useState([]);

    const totalPages = useMemo(
        () => Math.max(1, Math.ceil(totalCount / pageSize)),
        [totalCount, pageSize]
    );

    async function apiRequest(path, options = {}) {
        const headers = {
            ...(options.headers || {})
        };
        if (options.body && !headers['Content-Type']) {
            headers['Content-Type'] = 'application/json';
        }
        if (token) {
            headers.Authorization = `Bearer ${token}`;
        }

        const res = await fetch(`${API_BASE}${path}`, {
            ...options,
            headers
        });

        if (res.status === 401) {
            handleLogout('Oturum süresi doldu veya yetkisiz istek. Lütfen tekrar giriş yapın.');
            throw new Error('401 Yetkisiz');
        }

        if (!res.ok) {
            let message = `İstek başarısız (${res.status})`;
            try {
                const errBody = await res.json();
                if (errBody?.errors) {
                    const details = Object.values(errBody.errors).flat().join(' ');
                    if (details) message = details;
                } else {
                    message = errBody.message || errBody.title || message;
                }
            } catch {
                // JSON değilse varsayılan mesaj
            }
            throw new Error(message);
        }

        if (res.status === 204) return null;
        return res.json();
    }

    function handleLogout(msg = '') {
        setToken('');
        setUserInfo(null);
        setSelectedProject(null);
        setSelectedProjectId(null);
        localStorage.removeItem('thesis_token');
        localStorage.removeItem('thesis_user');
        if (msg) setError(msg);
    }

    async function handleAuthSubmit(e) {
        e.preventDefault();
        setError('');
        setInfo('');
        try {
            const endpoint = authMode === 'login' ? '/api/Auth/login' : '/api/Auth/register';
            const payload = authMode === 'login'
                ? { email, password }
                : { fullName, email, password, role };

            const data = await apiRequest(endpoint, {
                method: 'POST',
                body: JSON.stringify(payload)
            });

            const jwt = data.token ?? data.accessToken ?? '';
            if (!jwt) throw new Error('Sunucudan token alınamadı.');

            setToken(jwt);
            localStorage.setItem('thesis_token', jwt);

            const meta = {
                userId: data.userId,
                fullName: data.fullName || fullName,
                email: data.email || email,
                role: data.role || role
            };
            setUserInfo(meta);
            if (data.userId) {
                setAdvisorId(data.userId);
            }
            localStorage.setItem('thesis_user', JSON.stringify(meta));
            setPageNumber(1);
        } catch (err) {
            setError(err.message);
        }
    }

    async function loadProjects(targetPage = pageNumber) {
        if (!token) return;
        try {
            const data = await apiRequest(`/api/Projects?pageNumber=${targetPage}&pageSize=${pageSize}`);
            const items = data.items ?? data.Items ?? (Array.isArray(data) ? data : []);
            const count = data.totalCount ?? data.TotalCount ?? items.length;
            setProjects(items);
            setTotalCount(count);
        } catch (err) {
            setError(err.message);
        }
    }

    async function loadProjectDetail(projectId) {
        if (!token || !projectId) return;
        try {
            const detail = await apiRequest(`/api/Projects/${projectId}`);
            setSelectedProject(detail);
            setSelectedProjectId(projectId);
        } catch (err) {
            setError(err.message);
        }
    }

    async function handleCreateProject(e) {
        e.preventDefault();
        setError('');
        setInfo('');
        try {
            const created = await apiRequest('/api/Projects', {
                method: 'POST',
                body: JSON.stringify({
                    title: newTitle,
                    summary: newSummary,
                    advisorId: advisorId || userInfo?.userId || DEFAULT_ADVISOR_ID
                })
            });
            setNewTitle('');
            setNewSummary('');
            setInfo('Yeni tez projesi oluşturuldu.');
            await loadProjects(1);
            setPageNumber(1);
            if (created?.id) {
                await loadProjectDetail(created.id);
            }
        } catch (err) {
            setError(err.message);
        }
    }

    async function handleAddMilestone(e) {
        e.preventDefault();
        if (!selectedProjectId) return;
        setError('');
        setInfo('');
        try {
            await apiRequest(`/api/Projects/${selectedProjectId}/milestones`, {
                method: 'POST',
                body: JSON.stringify({
                    title: milestoneTitle,
                    notes: milestoneNotes
                })
            });
            setMilestoneTitle('');
            setMilestoneNotes('');
            setInfo('Alt kayıt (milestone) eklendi.');
            await loadProjectDetail(selectedProjectId);
            await loadProjects(pageNumber);
        } catch (err) {
            setError(err.message);
        }
    }

    async function handleReviewMilestone(milestoneId) {
        if (!selectedProjectId) return;
        setError('');
        setInfo('');
        try {
            await apiRequest(`/api/Projects/${selectedProjectId}/milestones/${milestoneId}/review`, {
                method: 'PATCH',
                body: JSON.stringify({
                    status: reviewStatus,
                    advisorFeedback: reviewComment || 'İncelendi.'
                })
            });
            setReviewComment('');
            setInfo('Değerlendirme kaydedildi.');
            await loadProjectDetail(selectedProjectId);
            await loadProjects(pageNumber);
        } catch (err) {
            setError(err.message);
        }
    }

    useEffect(() => {
        if (!token) return;
        loadProjects(pageNumber);
    }, [token, pageNumber]);

    useEffect(() => {
        if (!token) return;

        const connection = new signalR.HubConnectionBuilder()
            .withUrl(`${API_BASE}/hubs/thesis`, {
                accessTokenFactory: () => token
            })
            .withAutomaticReconnect()
            .build();

        const pushEvent = (label, payload) => {
            const text = typeof payload === 'string' ? payload : JSON.stringify(payload);
            setNotifications((prev) => [`[${new Date().toLocaleTimeString('tr-TR')}] ${label}: ${text}`, ...prev].slice(0, 25));
            loadProjects(pageNumber);
            if (selectedProjectId) {
                loadProjectDetail(selectedProjectId);
            }
        };

        connection.on('MilestoneCreated', (payload) => pushEvent('MilestoneCreated', payload));
        connection.on('ProjectCreated', (payload) => pushEvent('ProjectCreated', payload));

        connection.start().catch(() => { });

        return () => {
            connection.stop();
        };
    }, [token, pageNumber, selectedProjectId]);

    useEffect(() => {
        if (!selectedProjectId) return;
        const connection = new signalR.HubConnectionBuilder()
            .withUrl(`${API_BASE}/hubs/thesis`, {
                accessTokenFactory: () => token
            })
            .withAutomaticReconnect()
            .build();

      connection.on('MilestoneReviewed', (payload) => { const label = payload?.title || payload?.milestoneTitle || 'MilestoneReviewed'; const stamp = new Date().toLocaleTimeString('tr-TR'); setNotifications((prev) => ['[' + stamp + '] ' + label, ...prev.slice(0, 25)]); loadProjects(pageNumber); loadProjectDetail(selectedProjectId); });
        connection.start()
          .then(() => connection.invoke('JoinProjectGroup', String(selectedProjectId)).catch(() => { }))
            .catch(() => { });

        return () => {
            connection.invoke('LeaveProjectGroup', String(selectedProjectId)).catch(() => { });
            connection.stop();
        };
    }, [selectedProjectId, token]);

    const milestones = selectedProject?.milestones ?? selectedProject?.Milestones ?? [];

    return (
        <main style={styles.page}>
            <header style={styles.header}>
                <div>
                    <h1 style={styles.title}>Tez Danışmanlık Portalı</h1>
                    <p style={styles.subtitle}>JWT + Sayfalama + 1-N Alt Kayıt + SignalR Canlı Oda</p>
                </div>
                {token && (
                    <div style={styles.userBox}>
                        <span>{userInfo?.fullName || userInfo?.email} ({userInfo?.role || 'User'})</span>
                        <button style={styles.secondaryBtn} onClick={() => handleLogout()}>Çıkış Yap</button>
                    </div>
                )}
            </header>

            {error && <div style={styles.errorBox}>{error}</div>}
            {info && <div style={styles.infoBox}>{info}</div>}

            {!token ? (
                <section style={styles.card}>
                    <div style={styles.tabRow}>
                        <button
                            type="button"
                            style={authMode === 'login' ? styles.activeTab : styles.tab}
                            onClick={() => { setAuthMode('login'); setError(''); }}
                        >
                            Giriş Yap
                        </button>
                        <button
                            type="button"
                            style={authMode === 'register' ? styles.activeTab : styles.tab}
                            onClick={() => { setAuthMode('register'); setError(''); }}
                        >
                            Kayıt Ol
                        </button>
                    </div>

                    <form onSubmit={handleAuthSubmit} style={styles.form}>
                        {authMode === 'register' && (
                            <>
                                <input
                                    style={styles.input}
                                    value={fullName}
                                    onChange={(e) => setFullName(e.target.value)}
                                    placeholder="Ad Soyad"
                                    required
                                />
                                <select
                                    style={styles.input}
                                    value={role}
                                    onChange={(e) => setRole(e.target.value)}
                                >
                                    <option value="Student">Student (Öğrenci)</option>
                                    <option value="Advisor">Advisor (Danışman)</option>
                                </select>
                            </>
                        )}
                        <input
                            style={styles.input}
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            placeholder="E-posta"
                            required
                        />
                        <input
                            style={styles.input}
                            type="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            placeholder="Şifre"
                            required
                        />
                        <button style={styles.primaryBtn} type="submit">
                            {authMode === 'login' ? 'Giriş Yap' : 'Kayıt Ol ve Giriş Yap'}
                        </button>
                    </form>
                </section>
            ) : (
                <div style={styles.grid}>
                    <section style={styles.card}>
                        <h2 style={styles.sectionTitle}>Yeni Tez Projesi</h2>
                        <form onSubmit={handleCreateProject} style={styles.form}>
                            <input
                                style={styles.input}
                                value={newTitle}
                                onChange={(e) => setNewTitle(e.target.value)}
                                placeholder="Proje Başlığı"
                                required
                            />
                            <textarea
                                style={styles.textarea}
                                value={newSummary}
                                onChange={(e) => setNewSummary(e.target.value)}
                                placeholder="Kısa Özet / Araştırma Kapsamı"
                                rows={3}
                                required
                            />
                            <input
                                style={styles.input}
                                value={advisorId}
                                onChange={(e) => setAdvisorId(e.target.value)}
                                placeholder="Danışman ID (AdvisorId GUID)"
                                required
                            />
                            <button style={styles.primaryBtn} type="submit">Projeyi Kaydet</button>
                        </form>

                        <div style={styles.listHeader}>
                            <h2 style={styles.sectionTitle}>Projeler ({totalCount})</h2>
                            <div style={styles.pager}>
                                <button
                                    style={styles.secondaryBtn}
                                    disabled={pageNumber <= 1}
                                    onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
                                >
                                    Önceki
                                </button>
                                <span>{pageNumber} / {totalPages}</span>
                                <button
                                    style={styles.secondaryBtn}
                                    disabled={pageNumber >= totalPages}
                                    onClick={() => setPageNumber((p) => Math.min(totalPages, p + 1))}
                                >
                                    Sonraki
                                </button>
                            </div>
                        </div>

                        <div style={styles.cardList}>
                            {projects.map((p) => {
                                const active = p.id === selectedProjectId;
                                return (
                                    <div
                                        key={p.id}
                                        style={{
                                            ...styles.projectCard,
                                            borderColor: active ? '#2563eb' : '#cbd5e1'
                                        }}
                                        onClick={() => loadProjectDetail(p.id)}
                                    >
                                        <div style={styles.cardTop}>
                                            <strong>{p.title}</strong>
                                            <span style={styles.badge}>{p.status || 'Draft'}</span>
                                        </div>
                                        <p style={styles.muted}>{p.summary}</p>
                                    </div>
                                );
                            })}
                        </div>
                    </section>

                    <aside style={styles.sideCol}>
                        <section style={styles.card}>
                            <h2 style={styles.sectionTitle}>Proje Detayı & Alt Kayıtlar</h2>
                            {!selectedProject ? (
                                <p style={styles.muted}>Detay ve canlı oda için soldan bir proje kartı seçin.</p>
                            ) : (
                                <>
                                    <h3 style={styles.detailTitle}>{selectedProject.title}</h3>
                                    <p style={styles.muted}>{selectedProject.summary}</p>

                                    <form onSubmit={handleAddMilestone} style={styles.form}>
                                        <input
                                            style={styles.input}
                                            value={milestoneTitle}
                                            onChange={(e) => setMilestoneTitle(e.target.value)}
                                            placeholder="Yeni Alt Kayıt Başlığı (ör. Literatür Taraması)"
                                            required
                                        />
                                        <input
                                            style={styles.input}
                                            value={milestoneNotes}
                                            onChange={(e) => setMilestoneNotes(e.target.value)}
                                            placeholder="Not / Teslim Bağlantısı"
                                        />
                                        <button style={styles.primaryBtn} type="submit">Alt Kayıt Ekle</button>
                                    </form>

                                    <div style={styles.reviewBar}>
                                        <select
                                            style={styles.input}
                                            value={reviewStatus}
                                            onChange={(e) => setReviewStatus(e.target.value)}
                                        >
                                            <option value="Approved">Approved</option>
                                            <option value="RevisionRequested">RevisionRequested</option>
                                        </select>
                                        <input
                                            style={styles.input}
                                            value={reviewComment}
                                            onChange={(e) => setReviewComment(e.target.value)}
                                            placeholder="Danışman yorumu"
                                        />
                                    </div>

                                    <div style={styles.milestoneList}>
                                        {milestones.length === 0 ? (
                                            <p style={styles.muted}>Henüz alt kayıt yok.</p>
                                        ) : (
                                            milestones.map((m) => (
                                                <div key={m.id} style={styles.milestoneCard}>
                                                    <div style={styles.cardTop}>
                                                        <strong>{m.title}</strong>
                                                        <span style={styles.badge}>{m.status || 'Pending'}</span>
                                                    </div>
                                                    {m.notes && <p style={styles.muted}>{m.notes}</p>}
                                                    {m.reviewComment && (
                                                        <p style={styles.comment}>Yorum: {m.reviewComment}</p>
                                                    )}
                                                    <button
                                                        style={styles.secondaryBtn}
                                                        onClick={() => handleReviewMilestone(m.id)}
                                                    >
                                                        İncelemeyi Kaydet
                                                    </button>
                                                </div>
                                            ))
                                        )}
                                    </div>
                                </>
                            )}
                        </section>

                        <section style={styles.card}>
                            <h2 style={styles.sectionTitle}>Canlı Bildirimler (SignalR)</h2>
                            <ul style={styles.notifList}>
                                {notifications.length === 0 ? (
                                    <li style={styles.muted}>Henüz canlı olay düşmedi.</li>
                                ) : (
                                    notifications.map((n, i) => <li key={i} style={styles.notifItem}>{n}</li>)
                                )}
                            </ul>
                        </section>
                    </aside>
                </div>
            )}
        </main>
    );
}

const styles = {
    page: { maxWidth: 1180, margin: '24px auto', padding: '0 16px', fontFamily: 'Segoe UI, sans-serif', color: '#0f172a' },
    header: { display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 18, gap: 12, flexWrap: 'wrap' },
    title: { margin: 0, fontSize: 28 },
    subtitle: { margin: '4px 0 0', color: '#475569' },
    userBox: { display: 'flex', alignItems: 'center', gap: 10 },
    grid: { display: 'grid', gridTemplateColumns: '1.2fr 1fr', gap: 18, alignItems: 'start' },
    sideCol: { display: 'grid', gap: 18 },
    card: { background: '#fff', border: '1px solid #e2e8f0', borderRadius: 12, padding: 16, boxShadow: '0 1px 3px rgba(0,0,0,0.05)' },
    sectionTitle: { margin: '0 0 12px', fontSize: 18 },
    detailTitle: { margin: '0 0 6px', fontSize: 20 },
    form: { display: 'grid', gap: 10, marginBottom: 14 },
    input: { padding: '9px 11px', borderRadius: 8, border: '1px solid #cbd5e1', fontSize: 14 },
    textarea: { padding: '9px 11px', borderRadius: 8, border: '1px solid #cbd5e1', fontSize: 14, resize: 'vertical' },
    primaryBtn: { padding: '10px 14px', borderRadius: 8, border: 'none', background: '#2563eb', color: '#fff', fontWeight: 600, cursor: 'pointer' },
    secondaryBtn: { padding: '7px 12px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#f8fafc', color: '#0f172a', cursor: 'pointer' },
    tabRow: { display: 'flex', gap: 8, marginBottom: 12 },
    tab: { flex: 1, padding: 9, borderRadius: 8, border: '1px solid #cbd5e1', background: '#f8fafc', cursor: 'pointer' },
    activeTab: { flex: 1, padding: 9, borderRadius: 8, border: '1px solid #2563eb', background: '#dbeafe', color: '#1d4ed8', fontWeight: 600, cursor: 'pointer' },
    listHeader: { display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginTop: 8, gap: 8, flexWrap: 'wrap' },
    pager: { display: 'flex', alignItems: 'center', gap: 8 },
    cardList: { display: 'grid', gap: 10 },
    projectCard: { border: '2px solid #cbd5e1', borderRadius: 10, padding: 12, cursor: 'pointer', background: '#f8fafc' },
    milestoneList: { display: 'grid', gap: 10, marginTop: 10 },
    milestoneCard: { border: '1px solid #e2e8f0', borderRadius: 10, padding: 12, background: '#f8fafc', display: 'grid', gap: 6 },
    reviewBar: { display: 'grid', gridTemplateColumns: '1fr 1.4fr', gap: 8 },
    cardTop: { display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8 },
    badge: { fontSize: 12, padding: '2px 8px', borderRadius: 999, background: '#e2e8f0', color: '#1e293b' },
    muted: { margin: '4px 0', color: '#64748b', fontSize: 14 },
    comment: { margin: 0, color: '#0f766e', fontSize: 13 },
    errorBox: { background: '#fee2e2', color: '#991b1b', padding: 12, borderRadius: 8, marginBottom: 12 },
    infoBox: { background: '#dcfce7', color: '#166534', padding: 12, borderRadius: 8, marginBottom: 12 },
    notifList: { margin: 0, paddingLeft: 18, display: 'grid', gap: 6 },
    notifItem: { fontSize: 13, wordBreak: 'break-word' }
};
