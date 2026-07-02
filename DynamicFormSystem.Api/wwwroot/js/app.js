const els = {
    loginSection: document.getElementById('login-section'),
    loginForm: document.getElementById('login-form'),
    loginError: document.getElementById('login-error'),
    formSection: document.getElementById('form-section'),
    sectionTitle: document.getElementById('section-title'),
    logoutBtn: document.getElementById('logout-btn'),
    dynamicForm: document.getElementById('dynamic-form'),
    fieldsContainer: document.getElementById('fields-container'),
    submitBtn: document.getElementById('submit-btn'),
    formStatus: document.getElementById('form-status'),
};

let currentConfig = null;

// ---------- Auth ----------

function getToken() { return sessionStorage.getItem('dfs_token'); }
function setToken(token) { sessionStorage.setItem('dfs_token', token); }
function clearToken() { sessionStorage.removeItem('dfs_token'); }

async function authFetch(url, options = {}) {
    const token = getToken();
    const headers = {
        ...(options.headers || {}),
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
    };
    const response = await fetch(url, { ...options, headers });
    if (response.status === 401) {
        clearToken();
        showLogin('Your session has expired. Please log in again.');
    }
    return response;
}

function showLogin(message) {
    els.formSection.classList.add('hidden');
    els.loginSection.classList.remove('hidden');
    els.loginError.textContent = message || '';
}

function showForm() {
    els.loginSection.classList.add('hidden');
    els.formSection.classList.remove('hidden');
}

els.loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    els.loginError.textContent = '';

    const username = document.getElementById('username').value.trim();
    const password = document.getElementById('password').value;

    try {
        const response = await fetch('/api/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, password }),
        });

        if (!response.ok) {
            const body = await response.json().catch(() => ({}));
            els.loginError.textContent = body.message || 'Login failed. Please check your credentials.';
            return;
        }

        const data = await response.json();
        setToken(data.token);
        showForm();
        await loadFormConfig();
    } catch (err) {
        console.error(err);
        els.loginError.textContent = 'Could not reach the server. Please try again.';
    }
});

els.logoutBtn.addEventListener('click', () => {
    clearToken();
    els.dynamicForm.reset();
    els.fieldsContainer.innerHTML = '';
    showLogin();
});

// ---------- Field rendering (extensible dispatch table) ----------

const FIELD_RENDERERS = {
    text: renderTextField,
    textarea: renderTextareaField,
    dropdown: renderDropdownField,
    checkbox: renderCheckboxField,
};

function renderField(field) {
    const renderer = FIELD_RENDERERS[field.type];
    if (!renderer) {
        console.warn(`No renderer for field type "${field.type}" (field: ${field.id}). Falling back to text.`);
        return renderTextField(field);
    }
    return renderer(field);
}

function buildFieldWrapper(field) {
    const wrapper = document.createElement('div');
    wrapper.className = 'form-field';
    if (field.columnSpan >= 2) wrapper.classList.add('span-2');

    const label = document.createElement('label');
    label.setAttribute('for', field.id);
    label.textContent = field.label;
    if (field.required) {
        const marker = document.createElement('span');
        marker.className = 'required-marker';
        marker.textContent = '*';
        marker.setAttribute('aria-hidden', 'true');
        label.appendChild(marker);
    }
    wrapper.appendChild(label);
    return wrapper;
}

function buildErrorSpan(field) {
    const error = document.createElement('span');
    error.className = 'field-error';
    error.id = `error-${field.id}`;
    error.setAttribute('role', 'alert');
    return error;
}

function renderTextField(field) {
    const wrapper = buildFieldWrapper(field);
    const input = document.createElement('input');
    input.type = 'text';
    input.id = field.id;
    input.name = field.id;
    if (field.placeholder) input.placeholder = field.placeholder;
    if (field.defaultValue) input.value = field.defaultValue;
    wrapper.appendChild(input);
    wrapper.appendChild(buildErrorSpan(field));
    return wrapper;
}

function renderTextareaField(field) {
    const wrapper = buildFieldWrapper(field);
    const textarea = document.createElement('textarea');
    textarea.id = field.id;
    textarea.name = field.id;
    if (field.placeholder) textarea.placeholder = field.placeholder;
    if (field.defaultValue) textarea.value = field.defaultValue;
    wrapper.appendChild(textarea);
    wrapper.appendChild(buildErrorSpan(field));
    return wrapper;
}

function renderDropdownField(field) {
    const wrapper = buildFieldWrapper(field);
    const select = document.createElement('select');
    select.id = field.id;
    select.name = field.id;

    if (!field.defaultValue) {
        const blank = document.createElement('option');
        blank.value = '';
        blank.textContent = field.placeholder || 'Select...';
        select.appendChild(blank);
    }

    (field.options || []).forEach((optionValue) => {
        const option = document.createElement('option');
        option.value = optionValue;
        option.textContent = optionValue;
        if (field.defaultValue === optionValue) option.selected = true;
        select.appendChild(option);
    });

    wrapper.appendChild(select);
    wrapper.appendChild(buildErrorSpan(field));
    return wrapper;
}

function renderCheckboxField(field) {
    const wrapper = buildFieldWrapper(field);
    const input = document.createElement('input');
    input.type = 'checkbox';
    input.id = field.id;
    input.name = field.id;
    if (field.defaultValue === 'true') input.checked = true;
    wrapper.appendChild(input);
    wrapper.appendChild(buildErrorSpan(field));
    return wrapper;
}

// ---------- Config loading ----------

async function loadFormConfig() {
    try {
        const response = await authFetch('/api/form-config');
        if (!response.ok) {
            if (response.status !== 401) setStatus('error', 'Could not load the form configuration.');
            return;
        }

        currentConfig = await response.json();
        els.sectionTitle.textContent = currentConfig.sectionTitle;

        els.fieldsContainer.innerHTML = '';
        currentConfig.fields
            .slice()
            .sort((a, b) => a.order - b.order)
            .forEach((field) => els.fieldsContainer.appendChild(renderField(field)));

        // Part 6 adds real-time validation gating; enabled here so the
        // submit -> server-validation path is testable end-to-end already.
        els.submitBtn.disabled = false;
    } catch (err) {
        console.error(err);
        setStatus('error', 'Could not reach the server.');
    }
}

// ---------- Submit ----------

function clearFieldErrors() {
    document.querySelectorAll('.field-error').forEach((el) => (el.textContent = ''));
}

function setStatus(kind, message) {
    els.formStatus.textContent = message;
    els.formStatus.className = `form-status ${kind}`;
    els.formStatus.classList.remove('hidden');
}

function clearStatus() {
    els.formStatus.textContent = '';
    els.formStatus.classList.add('hidden');
}

els.dynamicForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    clearStatus();
    clearFieldErrors();

    const formData = new FormData(els.dynamicForm);
    const values = {};
    (currentConfig?.fields || []).forEach((field) => {
        values[field.id] = field.type === 'checkbox'
            ? (document.getElementById(field.id)?.checked ? 'true' : 'false')
            : (formData.get(field.id) || '');
    });

    try {
        const response = await authFetch('/api/form-submit', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ formId: currentConfig?.formId, version: currentConfig?.version, values }),
        });

        if (response.status === 401) return; // authFetch already routed back to login

        const body = await response.json().catch(() => ({}));

        if (response.ok) {
            setStatus('success', `${body.message} (record ${body.recordId})`);
            return;
        }

        if (response.status === 400 && Array.isArray(body.errors)) {
            body.errors.forEach((err) => {
                const target = document.getElementById(`error-${err.field}`);
                if (target) target.textContent = err.message;
            });
            setStatus('error', 'Please fix the errors below and try again.');
            return;
        }

        setStatus('error', body.message || 'Something went wrong submitting the form.');
    } catch (err) {
        console.error(err);
        setStatus('error', 'Could not reach the server.');
    }
});

// ---------- Init ----------

if (getToken()) {
    showForm();
    loadFormConfig();
} else {
    showLogin();
}