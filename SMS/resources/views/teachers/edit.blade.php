@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
    if ($isEnableServer) {
        $teacherProfileImgPath = $imagePathPrefix . '/preview.svg';
    } else {
        $teacherProfileImgPath = '/preview.svg';
    }   
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-4">
                    {{-- <div class="col "> --}}
                        <div class="d-flex flex-wrap  justify-content-between align-items-center">
                            <p class="ms-3 fw-bold" style="font-size:20px"> @lang('localizationkeys.EditTeacher')</p>
                            <div class="d-flex gap-2 me-3">
                                <button type="button" class="btn-outline-primary  btn "
                                    onclick="document.getElementById('studentForm').submit();">
                                     @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ url()->previous() }}">
                                    <button type="button" class="btn-outline-danger  btn">
                                    @lang('localizationkeys.Cancel')
                                    </button>
                                </a>
                            </div>
                        </div>

                        @include('session-messages')

                        <div class="mb-4">
                            <form class="row mx-2" action="{{ route('teacher.update') }}" method="POST"
                                enctype="multipart/form-data" id="studentForm">
                                @csrf
                                <input type="hidden" name="teacher_id" value="{{ $teacher->id }}">
                                <div class="col-lg-6">
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div class="" style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.BasicInfo')</p>
                                        </div>
                                        <div class=" col-12 col-md-6   ">
                                            <div class="d-flex flex-column rounded-3 justify-content-center align-items-center "
                                                style="border: 1px dashed #ccc;">
                                                <img id="previewImage" src="{{ asset($teacherProfileImgPath) }}"
                                                    alt="Preview" style="max-width: 100%; height: 155px;  padding: 5px;">
                                                <input class="form-control visually-hidden" type="file" id="formFile"
                                                    name="photo" accept="image/*">
                                                <label for="formFile"
                                                    class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                    style="cursor: pointer; width: fit-content;">
                                                    @lang('localizationkeys.SelectProfile')
                                                </label>
                                            </div>
                                            <div class="row">
                                                <div class="mb-2">
                                                    <label for="inputTeacherLevel"
                                                        class="form-label fw-bold">@lang('localizationkeys.Position')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                                    <select id="inputTeacherLevel" class="form-select"
                                                        style="font-size: 12px" name="teacher_level" required>
                                                        <option value="" disabled selected>
                                                            @lang('localizationkeys.SelectPosition')</option>
                                                        <option value="Founder" {{ $teacher->teacher_level == 'Founder' ? 'selected' : null }}>
                                                            @lang('localizationkeys.Founder')
                                                        </option>
                                                        <option value="ကျောင်းအုပ်ကြီး" {{ $teacher->teacher_level == 'ကျောင်းအုပ်ကြီး' ? 'selected' : null }}>
                                                            @lang('localizationkeys.Headmaster')
                                                        </option>
                                                        <option value="မူလတန်းပြ" {{ $teacher->teacher_level == 'မူလတန်းပြ' ? 'selected' : null }}>
                                                            @lang('localizationkeys.PrimaryTeacher')
                                                        </option>
                                                        <option value="အလယ်တန်း​ပြ" {{ $teacher->teacher_level == 'အလယ်တန်း​ပြ' ? 'selected' : null }}>
                                                            @lang('localizationkeys.MiddleTeacher')
                                                        </option>
                                                        <option value="အထက်တန်းပြ" {{ $teacher->teacher_level == 'အထက်တန်းပြ' ? 'selected' : null }}>
                                                            @lang('localizationkeys.HighTeacher')
                                                        </option>
                                                        <option value="ကွန်ပြူတာဆရာ" {{ $teacher->teacher_level == 'ကွန်ပြူတာဆရာ' ? 'selected' : null }}>
                                                            @lang('localizationkeys.ComputerTeacher')
                                                        </option>
                                                        <option value="ကျောင်းဝန်ထမ်း" {{ $teacher->teacher_level == 'ကျောင်းဝန်ထမ်း' ? 'selected' : null }}>
                                                            @lang('localizationkeys.Staff')
                                                        </option>
                                                    </select>
                                                </div>
                                            </div>
                                            <div>
                                                <label for="inputTeacherLevel"
                                                    class="form-label fw-bold">@lang('localizationkeys.JoinedDate')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="form-control" id="joined_date_edit"
                                                    style="font-size: 12px" name="joined_date" required
                                                    placeholder="dd/mm/yyyy"
                                                    value="{{ $teacher->joined_date ? \Carbon\Carbon::parse($teacher->joined_date)->format('d/m/Y') : '' }}"
                                                    autocomplete="off">
                                            </div>
                                        </div>
                                        <div class="flex-column col ">
                                            <div class="col pt-1">
                                                <label for="inputFirstName" class="form-label w-100">
                                                    <div class="d-flex justify-content-between fw-bold">
                                                        <p class="mb-0">Name In Myanmar<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <p class="mb-0">မြန်မာဘာသာဖြင့်</p>
                                                    </div>
                                                </label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputFirstName" name="first_name" placeholder="အမည်ထည့်သွင်းရန်"
                                                    required value="{{ $teacher->first_name }}">
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputLastName" class="form-label w-100">
                                                    <div class="d-flex justify-content-between fw-bold">
                                                        <p class="mb-0">Name In English<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <p class="mb-0">English</p>
                                                    </div>
                                                </label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputLastName" name="last_name" placeholder="type nane in english"
                                                    required value="{{ $teacher->last_name }}">
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputTrc"
                                                    class="form-label fw-bold">@lang('localizationkeys.TRCNumber')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputTrc" name="trc" required value="{{ $teacher->trc }}"
                                                    placeholder="Teacher TRC">
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputState"
                                                    class="form-label fw-bold">@lang('localizationkeys.Gender')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select id="inputState" style="font-size: 12px" style="font-size: 12px"
                                                    class="form-select" name="gender" required>
                                                    <option value="male" {{ old('gender', $teacher->gender) == 'male' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Male')
                                                    </option>
                                                    <option value="female" {{ old('gender', $teacher->gender) == 'female' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Female')
                                                    </option>
                                                </select>
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputState"
                                                    class="form-label fw-bold">@lang('localizationkeys.ServiceYear')</label>
                                                <input type="text" class="form-control" id="serviceyear_edit" readonly
                                                    style="font-size: 12px" name="serviceyear"
                                                    value="">
                                            </div>
                                        </div>
                                    </div>
                                    {{-- Teacher info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.TeacherInfo')
                                            </p>
                                        </div>
                                        <div class="col-12 col-md-6 py-2">
                                            <label for="nrc"
                                                class="form-label fw-bold">@lang('localizationkeys.NRCNumber')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control" id="nrc"
                                                name="nrc" required value="{{ $teacher->nrc }}"
                                                placeholder="12/PaKa(N)123456">
                                        </div>
                                        <div class="col-12 col-md-6 py-2">
                                            <label for="education"
                                                class="form-label fw-bold">@lang('localizationkeys.Education')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control" id="education"
                                                name="education" placeholder="eg.B.ED" value="{{ $teacher->education }}">
                                        </div>
                                        <div class="col-12 col-md-6 py-2">
                                            <label for="inputPhone"
                                                class="form-label fw-bold">@lang('localizationkeys.Phone')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control" id="inputPhone"
                                                name="phone" placeholder="+959 01......" required
                                                value="{{ $teacher->phone }}">
                                        </div>
                                        <div class="col-12 col-md-6 pt-2">
                                            <label for="inputTeacherFees"
                                                class="form-label fw-bold">@lang('localizationkeys.Salary')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="number" style="font-size: 12px" class="form-control"
                                                id="inputTeacherFees" name="teacher_fees" required
                                                value="{{ $teacher->teacher_fees }}" placeholder="00000.00">
                                        </div>
                                    </div>
                                </div>
                                {{-- Right Side --}}
                                <div class="col-lg-6">
                                    {{-- login info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #F79009;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.LoginInfo')</p>
                                        </div>
                                        <div class="row mb-10 pt-2">
                                            <div class="col ms-3 ">
                                                <label for="inputEmail4"
                                                    class="form-label fw-bold">@lang('localizationkeys.UserName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputUserName" name="username" required
                                                    placeholder="Enter User Name" value="{{ $teacher->username }}">
                                            </div>
                                            <div class="col">
                                                <label for="inputPassword4"
                                                    class="form-label fw-bold">@lang('localizationkeys.Password')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="hidden" name="password" value="{{ $teacher->password }}">
                                                <input type="password" style="font-size: 12px" class="form-control"
                                                    id="inputPassword4" name="password2" disabled
                                                    placeholder="Leave blank to keep current password">
                                            </div>
                                        </div>
                                    </div>
                                    {{-- address info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.AddressInfo')
                                            </p>
                                        </div>
                                        <div class="col-md-6 pt-2">
                                            <label for="inputAddress"
                                                class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputAddress" name="address" placeholder="634 Main St" required
                                                value="{{ $teacher->address }}">
                                        </div>
                                        <div class="col-md-6 pt-2">
                                            <label for="inputNationality"
                                                class="form-label fw-bold">@lang('localizationkeys.Nationality')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputNationality" name="nationality"
                                                placeholder="e.g. Myanmar, Thai, ..." required
                                                value="{{ $teacher->nationality }}">
                                        </div>

                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="region_states_id" id="regions_state_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectRegionStates')
                                                </option>
                                                @foreach ($regions as $region)
                                                    <option value="{{ $region->id }}" {{ $region->id == $teacher->division ? 'selected' : '' }}>
                                                        {{ $region->region_state_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('region_states_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="distinct_id" id="distinct_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectDistinct')</option>
                                                @foreach ($distincts as $dist)
                                                    <option value="{{ $dist->id }}" {{ $dist->id == $teacher->distinct_geo ? 'selected' : '' }}>
                                                        {{ $dist->distinct_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('distinct_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="township_id" id="township_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectTownship')</option>
                                                @foreach ($townships as $town)
                                                    <option value="{{ $town->id }}" {{ $town->id == $teacher->township_id ? 'selected' : '' }}>
                                                        {{ $town->township_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('township_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="city_id" id="city_id" class="form-select"
                                                required>
                                                <option value="" disabled>@lang('localizationkeys.SelectCity')</option>
                                                @foreach ($cities as $city)
                                                    <option value="{{ $city->id }}" {{ $city->id == $teacher->city_id ? 'selected' : '' }}>
                                                        {{ $city->city_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('city_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                    </div>
                                    {{-- other info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                                <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                    <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                        @lang('localizationkeys.OtherInfo')</p>
                                                </div>
                                                <div class="col-12 col-md-6 py-2">
                                                    <label for="role"
                                                        class="form-label fw-bold">@lang('localizationkeys.Role')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                                    <select id="role" style="font-size: 12px" style="font-size: 12px"
                                                        class="form-select" name="role" required>
                                                        @foreach ($roles as $role)
                                                        <option value="{{ $role->name }}" {{ old('role', $teacher->role ??
                                                            '') == $role->name ? 'selected' : '' }}>
                                                            {{ $role->name }}
                                                        </option>
                                                        @endforeach
                                                    </select>
                                                </div>
                                                <div class=" col-12 col-md-6 py-2">
                                                    <label for="inputRemarks"
                                                        class="form-label">@lang('localizationkeys.Remarks')</label>
                                                    <textarea style="font-size: 12px" class="form-control fw-bold"
                                                        id="inputRemarks" name="remarks" required
                                                        placeholder="any notes or remarks">{{ $teacher->remarks }}</textarea>
                                                </div>
                                            </div>
                                </div>
                            </form>
                        </div>
                        @include('layouts.footer')
                    </div>
                </div>
            </div>
            <script>
               $(function () {
                    // Initialize Flatpickr
                    flatpickr("#joined_date_edit", {
                        enableTime: false,
                        dateFormat: "d/m/Y",
                        maxDate: "today",
                        onChange: function () {
                            calculateServiceYear();
                        }
                    });

                    // Also handle manual input typing
                    $('#joined_date_edit').on('change', function () {
                        calculateServiceYear();
                    });

                    function calculateServiceYear() {
                        const val = $('#joined_date_edit').val().trim();
                        if (!val) {
                            $('#serviceyear_edit').val('');
                            return;
                        }

                        const parts = val.split('/');
                        if (parts.length !== 3) {
                            $('#serviceyear_edit').val('');
                            return;
                        }

                        const day = parseInt(parts[0], 10);
                        const month = parseInt(parts[1], 10) - 1; // JS months 0-based
                        const year = parseInt(parts[2], 10);

                        const joinedDate = new Date(year, month, day);
                        const today = new Date();

                        if (isNaN(joinedDate.getTime())) {
                            $('#serviceyear_edit').val('');
                            return;
                        }

                        let years = today.getFullYear() - joinedDate.getFullYear();
                        let months = today.getMonth() - joinedDate.getMonth();

                        // Adjust months if day not reached
                        if (today.getDate() < joinedDate.getDate()) {
                            months--;
                        }

                        // Normalize negative months
                        if (months < 0) {
                            years--;
                            months += 12;
                        }

                        // Prevent negative values
                        if (years < 0) {
                            $('#serviceyear_edit').val('');
                            return;
                        }

                        $('#serviceyear_edit').val(
                            `${years} @lang('localizationkeys.Year') ${months} @lang('localizationkeys.Month')`
                        );
                    }

                    // Calculate on page load if value exists
                    if ($('#joined_date_edit').val()) {
                        calculateServiceYear();
                    }

                });

                document.addEventListener('DOMContentLoaded', function () {
                    const regionSelect = document.getElementById('regions_state_id');
                    const distinctSelect = document.getElementById('distinct_id');
                    const townshipSelect = document.getElementById('township_id');
                    const citySelect = document.getElementById('city_id');

                    const initialRegion = "{{ $teacher->division ?? '' }}";
                    const initialDistinct = "{{ $teacher->distinct_geo ?? '' }}";
                    const initialTownship = "{{ $teacher->township_id ?? '' }}";
                    const initialCity = "{{ $teacher->city_id ?? '' }}";

                    // Load Distincts
                    function loadDistincts(regionId, selectedId = null) {
                        distinctSelect.innerHTML = '<option value="" disabled selected>Select Distinct</option>';
                        townshipSelect.innerHTML = '<option value="" disabled selected>Select Township</option>';
                        citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';

                        if (!regionId) return;

                        fetch(`/distincts-by-region/${regionId}`)
                            .then(res => res.json())
                            .then(data => {
                                data.forEach(dist => {
                                    const selected = dist.id == selectedId ? 'selected' : '';
                                    distinctSelect.innerHTML +=
                                        `<option value="${dist.id}" ${selected}>${dist.distinct_name}</option>`;
                                });
                                if (selectedId) loadTownships(selectedId, initialTownship);
                            });
                    }

                    // Load Townships
                    function loadTownships(distinctId, selectedId = null) {
                        townshipSelect.innerHTML = '<option value="" disabled selected>Select Township</option>';
                        citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';

                        if (!distinctId) return;

                        fetch(`/townships-by-distinct/${distinctId}`)
                            .then(res => res.json())
                            .then(data => {
                                data.forEach(town => {
                                    const selected = town.id == selectedId ? 'selected' : '';
                                    townshipSelect.innerHTML +=
                                        `<option value="${town.id}" ${selected}>${town.township_name}</option>`;
                                });
                                if (selectedId) loadCities(selectedId, initialCity);
                            });
                    }

                    // Load Cities
                    function loadCities(townshipId, selectedId = null) {
                        citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';
                        if (!townshipId) return;

                        fetch(`/cities-by-township/${townshipId}`)
                            .then(res => res.json())
                            .then(data => {
                                data.forEach(city => {
                                    const selected = city.id == selectedId ? 'selected' : '';
                                    citySelect.innerHTML +=
                                        `<option value="${city.id}" ${selected}>${city.city_name}</option>`;
                                });
                            });
                    }

                    // Event listeners for cascading
                    regionSelect.addEventListener('change', e => {
                        const newRegion = e.target.value;
                        loadDistincts(newRegion);
                    });

                    distinctSelect.addEventListener('change', e => {
                        const newDistinct = e.target.value;
                        loadTownships(newDistinct);
                    });

                    townshipSelect.addEventListener('change', e => {
                        const newTownship = e.target.value;
                        loadCities(newTownship);
                    });

                    // Initialize with existing data
                    if (initialRegion) {
                        regionSelect.value = initialRegion;
                        loadDistincts(initialRegion, initialDistinct);
                    }
                });


                // Photo preview functionality
                document.getElementById('formFile').addEventListener('change', function (event) {
                    const file = event.target.files[0];
                    const previewImage = document.getElementById('previewImage');

                    if (file) {
                        const reader = new FileReader();
                        reader.onload = function (e) {
                            previewImage.src = e.target.result;
                            previewImage.style.display = 'block';
                        };
                        reader.readAsDataURL(file);
                    } else {
                        previewImage.src = '/preview.svg';
                    }
                });

            </script>
@endsection