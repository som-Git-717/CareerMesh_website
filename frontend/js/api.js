const API_BASE = (localStorage.getItem('apiBase') || 'http://localhost:5000').replace(/\/$/, '');

function setApiBase(url){ localStorage.setItem('apiBase', url); }

let auth = {
  access: localStorage.getItem('access') || '',
  refresh: localStorage.getItem('refresh') || ''
};

function saveAuth(){ localStorage.setItem('access', auth.access); localStorage.setItem('refresh', auth.refresh); }
function clearAuth(){ localStorage.removeItem('access'); localStorage.removeItem('refresh'); auth = { access:'', refresh:''}; }

async function api(path, opts={}){
  const headers = opts.headers || {};
  if(auth.access) headers['Authorization'] = `Bearer ${auth.access}`;
  headers['Content-Type'] = 'application/json';
  const res = await fetch(`${API_BASE}${path}`, { ...opts, headers });
  if(res.status === 401){
    // try refresh
    if(auth.refresh){
      const r = await fetch(`${API_BASE}/auth/refresh`, { method:'POST', headers:{'Content-Type':'application/json','Authorization':`Bearer ${auth.access}`}, body:JSON.stringify({ refreshToken: auth.refresh }) });
      if(r.ok){ const data = await r.json(); auth.access = data.accessToken; auth.refresh = data.refreshToken; saveAuth(); return api(path, opts); }
      clearAuth();
    }
  }
  return res;
}

export async function register({email,password,name,role}){
  const res = await fetch(`${API_BASE}/auth/register`, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify({email,password,name,role}) });
  if(!res.ok) throw new Error('register_failed');
  const data = await res.json(); auth.access = data.accessToken; auth.refresh=data.refreshToken; saveAuth();
}

export async function login({email,password}){
  const res = await fetch(`${API_BASE}/auth/login`, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify({email,password}) });
  if(!res.ok) throw new Error('login_failed');
  const data = await res.json(); auth.access = data.accessToken; auth.refresh=data.refreshToken; saveAuth();
}

export async function me(){ const r = await api('/me'); if(!r.ok) return null; return r.json(); }
export async function updateProfile({headline,skills}){ return api('/me',{ method:'PATCH', body: JSON.stringify({headline,skills})}); }
export async function processResume(text){ const r = await api('/me/resume',{ method:'POST', body: JSON.stringify({text})}); return r.json(); }

export async function listJobs({skills,sort='-createdAt',page=1,pageSize=20}){
  const qs = new URLSearchParams(); if(skills) qs.set('skills',skills); if(sort) qs.set('sort',sort); qs.set('page',page); qs.set('pageSize',pageSize);
  const r = await api(`/jobs?${qs.toString()}`); return r.json();
}
export async function postJob(job){ const r = await api('/jobs',{ method:'POST', body: JSON.stringify(job)}); return r.json(); }
export async function applyJob(jobId,{notes}){ const r = await api(`/jobs/${jobId}/apply`,{ method:'POST', body: JSON.stringify({notes})}); return r.json(); }

export async function listMentors({topic,price_lte,page=1,pageSize=20}){
  const qs = new URLSearchParams(); if(topic) qs.set('topic',topic); if(price_lte) qs.set('price_lte',price_lte); qs.set('page',page); qs.set('pageSize',pageSize);
  const r = await api(`/mentors?${qs.toString()}`); return r.json();
}
export async function upsertSlots({slots,hourlyRate,topics}){ return api('/mentors/slots',{ method:'POST', body: JSON.stringify({slots,hourlyRate,topics})}); }
export async function bookMentor(mentorId, slot){ const r = await api(`/mentors/${mentorId}/book`,{ method:'POST', body: JSON.stringify({slot})}); return r.json(); }

export async function ensureThread(withUser){ const r = await api(`/threads/with/${withUser}`,{ method:'POST'}); return r.json(); }
export async function getMessages(threadId){ const r = await api(`/threads/${threadId}/messages`); return r.json(); }
export async function sendMessage(threadId,to,body){ const r = await api(`/threads/${threadId}/messages?to=${encodeURIComponent(to)}`,{ method:'POST', body: JSON.stringify({body})}); return r.json(); }

export function logout(){ clearAuth(); }

export function setTokens({access,refresh}){ auth.access=access; auth.refresh=refresh; saveAuth(); }

