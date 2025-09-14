import { register, login, me, updateProfile, listJobs, postJob, applyJob, listMentors, upsertSlots, bookMentor, ensureThread, getMessages, sendMessage, logout } from './api.js';

const app = document.getElementById('app');
const nav = document.getElementById('nav');

function route(){
  const hash = location.hash.replace('#','') || 'home';
  renderNav();
  switch(hash){
    case 'home': renderHome(); break;
    case 'login': renderLogin(); break;
    case 'register': renderRegister(); break;
    case 'profile': renderProfile(); break;
    case 'jobs': renderJobs(); break;
    case 'mentors': renderMentors(); break;
    case 'admin': renderAdmin(); break;
    default: renderHome();
  }
}

function renderNav(){
  nav.innerHTML = `
    <a href="#home">Home</a>
    <a href="#jobs">Jobs</a>
    <a href="#mentors">Mentors</a>
    <a href="#profile">Profile</a>
    <a href="#admin">Admin</a>
    <a href="#login" id="loginLink">Login</a>
    <a href="#register">Register</a>
  `;
}

function section(title, inner){ return `<section><h2>${title}</h2>${inner}</section>`; }

async function renderHome(){
  const user = await me();
  app.innerHTML = section('Welcome', `<p class="muted">${user? 'Logged in as '+user.email : 'Please log in or register.'}</p>`);
}

function renderLogin(){
  app.innerHTML = section('Login', `
    <div class="grid">
      <input id="email" placeholder="Email" />
      <input id="password" type="password" placeholder="Password" />
      <button id="loginBtn">Login</button>
    </div>
  `);
  document.getElementById('loginBtn').onclick = async () => {
    try {
      await login({ email: val('email'), password: val('password') });
      location.hash = 'home';
    } catch { alert('Login failed'); }
  };
}

function renderRegister(){
  app.innerHTML = section('Register', `
    <div class="grid">
      <input id="name" placeholder="Name" />
      <input id="email" placeholder="Email" />
      <input id="password" type="password" placeholder="Password" />
      <select id="role">
        <option value="Learner">Learner</option>
        <option value="Mentor">Mentor</option>
        <option value="Recruiter">Recruiter</option>
      </select>
      <button id="registerBtn">Create account</button>
    </div>
  `);
  document.getElementById('registerBtn').onclick = async () => {
    try {
      await register({ name: val('name'), email: val('email'), password: val('password'), role: val('role') });
      location.hash = 'home';
    } catch { alert('Register failed'); }
  };
}

async function renderProfile(){
  const user = await me();
  if(!user){ app.innerHTML = section('Profile', '<p>Please login.</p>'); return; }
  app.innerHTML = section('Profile', `
    <div class="grid">
      <div>
        <label>Headline</label>
        <input id="headline" value="${user.headline||''}" />
      </div>
      <div>
        <label>Skills (comma separated)</label>
        <input id="skills" value="${(user.skills||[]).join(', ')}" />
      </div>
      <div class="row">
        <button id="saveBtn">Save</button>
        <button id="logoutBtn">Logout</button>
      </div>
    </div>
    `);
  document.getElementById('saveBtn').onclick = async () => {
    const skills = val('skills').split(',').map(s=>s.trim()).filter(Boolean);
    await updateProfile({ headline: val('headline'), skills });
    alert('Saved');
  };
  document.getElementById('logoutBtn').onclick = () => { logout(); alert('Logged out'); };
}

async function renderJobs(){
  const filters = section('Search Jobs', `
    <div class="grid cols-2">
      <input id="skillFilter" placeholder="Skills (js,css)" />
      <button id="searchJobs">Search</button>
    </div>
  `);
  app.innerHTML = filters + section('Results', `<div id="jobResults"></div>`) + section('Post Job (Recruiter)', `
    <div class="grid">
      <input id="j_title" placeholder="Title" />
      <input id="j_company" placeholder="Company" />
      <input id="j_skills" placeholder="Skills (js,css)" />
      <input id="j_location" placeholder="Location" />
      <textarea id="j_desc" placeholder="Description"></textarea>
      <button id="postJob">Post</button>
    </div>
  `);
  const search = async () => {
    const data = await listJobs({ skills: val('skillFilter') });
    const rows = data.items.map(j => `<tr><td>${j.title}</td><td>${j.company}</td><td>${(j.skills||[]).join(', ')}</td><td><button data-id="${j.id}" class="apply">Apply</button></td></tr>`).join('');
    document.getElementById('jobResults').innerHTML = `<table><thead><tr><th>Title</th><th>Company</th><th>Skills</th><th></th></tr></thead><tbody>${rows}</tbody></table>`;
    document.querySelectorAll('button.apply').forEach(btn => btn.onclick = async () => { await applyJob(btn.dataset.id, {notes:''}); alert('Applied'); });
  };
  document.getElementById('searchJobs').onclick = search; search();

  document.getElementById('postJob').onclick = async () => {
    await postJob({ title: val('j_title'), company: val('j_company'), skills: val('j_skills').split(',').map(s=>s.trim()).filter(Boolean), location: val('j_location'), description: val('j_desc') });
    alert('Posted');
  };
}

async function renderMentors(){
  app.innerHTML = section('Find Mentors', `
    <div class="grid cols-2">
      <input id="topic" placeholder="Topic (e.g., ml)" />
      <input id="price" type="number" placeholder="Max price" />
      <button id="searchMentors">Search</button>
    </div>
    <div id="mentorResults"></div>
  `) + section('My Slots (Mentor)', `
    <div class="grid">
      <input id="slots" placeholder="Slots ISO (comma)" />
      <input id="rate" type="number" placeholder="Hourly rate" />
      <input id="topics" placeholder="Topics (comma)" />
      <button id="saveSlots">Save Slots</button>
    </div>
  `);

  const doSearch = async () => {
    const data = await listMentors({ topic: val('topic'), price_lte: val('price') });
    const rows = data.items.map(m => `<tr><td>${(m.topics||[]).join(', ')}</td><td>${m.hourlyRate}</td><td>${(m.slots||[]).map(s=>new Date(s).toLocaleString()).join('<br/>')}</td><td><button class="book" data-id="${m.userId}" data-slot="${m.slots?.[0]||''}">Book first</button></td></tr>`).join('');
    document.getElementById('mentorResults').innerHTML = `<table><thead><tr><th>Topics</th><th>Rate</th><th>Slots</th><th></th></tr></thead><tbody>${rows}</tbody></table>`;
    document.querySelectorAll('button.book').forEach(btn => btn.onclick = async () => { if(!btn.dataset.slot) return alert('No slots'); const b = await bookMentor(btn.dataset.id, btn.dataset.slot); alert('Booked '+ new Date(b.slot).toLocaleString()); });
  };
  document.getElementById('searchMentors').onclick = doSearch; doSearch();

  document.getElementById('saveSlots').onclick = async () => {
    const slots = val('slots').split(',').map(s=>s.trim()).filter(Boolean).map(s=>new Date(s).toISOString());
    await upsertSlots({ slots, hourlyRate: parseFloat(val('rate')), topics: val('topics').split(',').map(s=>s.trim()).filter(Boolean)});
    alert('Saved');
  };
}

async function renderAdmin(){
  app.innerHTML = section('Admin', `<p>Use API directly for approvals and bans for now.</p>`);
}

function val(id){ return document.getElementById(id).value; }

window.addEventListener('hashchange', route);
route();

