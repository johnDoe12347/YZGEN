@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-4">
                {{-- <div class="col "> --}}
                    <div class="d-flex justify-content-between align-items-center">
                    <p class="display-6 fw-bold" style="font-size:20px"> @lang('localizationkeys.AddTeacher')</p>
                    <div class="d-flex gap-2 me-3"> 
                        <button type="button" class=" px-3 btn btn-outline-primary" onclick="document.getElementById('studentForm').submit();">
                    <i class="fa-solid fa-check"></i> @lang('localizationkeys.Save')
                    </button>
                    <a href="{{ route('teacher.list') }}">
                    <button type="button"  class=" px-3 btn btn-outline-danger">
                       <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                    </button>
                    </a>
                    
                    </div>
                    </div>
                     @include('session-messages')

                    <div class="mb-4">
                        <form class="row g-3" action="{{route('teacher.store')}}" method="POST" enctype="multipart/form-data" id="studentForm">
                            @csrf
                          <div class="row g-3 ps-4 " style="font-size: 12px">
                              <div class="row g-3 col flex bg-white-10 pb-3" style=" border-radius: 10px;">
                                <div class="" style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                <p style="color: #00A5BD;font-size:16px;font-weight:bold">@lang('localizationkeys.BasicInfo')</p>
                                </div>
                                
                                <div class=" col-6  " >
                                    <div class="d-flex flex-column rounded-3 justify-content-center align-items-center " style="border: 1px dashed #ccc;">
                                        <img id="previewImage" src="/public/preview.svg" alt="Preview"  style="max-width: 100%; height: 155px;  padding: 5px;">
                                        <input class="form-control visually-hidden" type="file" id="formFile" name="photo" accept="image/*">
                                        <label for="formFile" class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1" style="cursor: pointer; width: fit-content;">
                                            @lang('localizationkeys.SelectProfile')
                                        </label>
                                    </div>

                                <div class="row">
                                <div class="">
                                <label for="inputTeacherLevel" class="form-label fw-bold">@lang('localizationkeys.Position')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <select id="inputTeacherLevel" style="font-size: 12px" class="form-select" name="teacher_level" required>
                                    <option value="" disabled selected>@lang('localizationkeys.SelectPosition')</option>
                                    <option {{old('teacher_level') == 'Founder' ? 'selected' : ''}}>Founder</option>
                                    <option {{old('teacher_level') == 'ကျောင်းအုပ်ကြီး' ? 'selected' : ''}}>ကျောင်းအုပ်ကြီး</option>
                                    <option {{old('teacher_level') == 'မူလတန်းပြ' ? 'selected' : ''}}>မူလတန်းပြ</option>
                                    <option {{old('teacher_level') == 'အလယ်တန်း​ပြ' ? 'selected' : ''}}>အလယ်တန်း​ပြ</option>
                                    <option {{old('teacher_level') == 'အထက်တန်းပြ' ? 'selected' : ''}}>အထက်တန်းပြ</option>
                                    <option {{old('teacher_level') == 'ကွန်ပြူတာဆရာ' ? 'selected' : ''}}>ကွန်ပြူတာဆရာ</option>
                                    <option {{old('teacher_level') == 'ကျောင်းဝန်ထမ်း' ? 'selected' : ''}}>ကျောင်းဝန်ထမ်း</option>
                                </select>
                                @error('teacher_level')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                                                      
                                </div>
                                </div>
                                <div class="flex-column col ">
                                    <div class="col pt-1" >
                                        <label for="inputFirstName" class="form-label w-100">
                                        <div class="d-flex justify-content-between fw-bold">
                                            <p class="mb-0">Name In Myanmar</p>
                                            <p class="mb-0">မြန်မာဘာသာဖြင့်</p>
                                        </div>
                                        </label>                                      
                                        <input type="text" style="font-size: 12px" class="form-control" id="inputFirstName" name="first_name" placeholder="အမည်ထည့်သွင်းရန်" required value="{{old('first_name')}}">
                                        @error('first_name')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                        @enderror
                                    </div>
                                    <div class="col pt-2">
                                        <label for="inputLastName" class="form-label w-100">
                                        <div class="d-flex justify-content-between fw-bold">
                                            <p class="mb-0">Name In English</p>
                                            <p class="mb-0">English</p>
                                        </div>
                                        </label>  
                                        <input type="text" style="font-size: 12px"  class="form-control" id="inputLastName" name="last_name" placeholder="type nane in english" required value="{{old('last_name')}}">
                                        @error('last_name')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                        @enderror
                                    </div>
                                    <div class="col pt-2">
                                        <label for="inputTrc" class="form-label fw-bold">@lang('localizationkeys.TRCNumber')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="text" style="font-size: 12px" class="form-control" id="inputTrc" name="trc" required value="{{old('trc')}}" placeholder="Teacher TRC">
                                        @error('trc')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                        @enderror
                                    </div>
                                    <div class="col pt-2">
                                    <label for="inputState" class="form-label fw-bold">@lang('localizationkeys.Gender')</label>
                                    <select id="inputState" style="font-size: 12px"  style="font-size: 12px" class="form-select" name="gender" required>
                                        <option value="Male" {{old('gender') == 'male' ? 'selected' : ''}}>@lang('localizationkeys.Male')</option>
                                        <option value="Female" {{old('gender') == 'female' ? 'selected' : ''}}>@lang('localizationkeys.Female')</option>
                                    </select>
                            </div>
                                </div>
                              </div>
                            <div class=" g-3 col flex p-3 bg-white-10 ms-3 " style=" border-radius: 10px; height: 150px;">
                                                          
                               <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                    <p style="color: #F79009;font-size:16px;font-weight:bold">@lang('localizationkeys.LoginInfo')</p>
                                </div>
                             <div class="row mb-10 pt-2">
                             <div class="col ms-3 ">
                                <label for="inputEmail4" class="form-label fw-bold">@lang('localizationkeys.UserName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" style="font-size: 12px"  class="form-control" id="inputUserName" name="username" required placeholder="Enter User Name" value="{{old('username')}}">
                                @error('username')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                             </div>
                             <div class="col">
                                <label for="inputPassword4" class="form-label fw-bold">@lang('localizationkeys.Password')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="password" style="font-size: 12px"  style="font-size: 12px" class="form-control" id="inputPassword" name="password" required>
                                @error('password')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                            </div>
                                
                            </div>
                            {{-- Address Information --}}
                            <div class="g-3 col flex p-3  bg-white-10  " style=" border-radius: 10px; margin-top: 40px;">
                            <div class="row">
                               <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                    <p style="color: #00A5BD;font-size:16px;font-weight:bold">@lang('localizationkeys.AddressInfo')</p>
                                </div>
                                <div class="col-md-6 pt-2">
                                <label for="inputAddress" class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" style="font-size: 12px" class="form-control" id="inputAddress" name="address" placeholder="634 Main St" required value="{{old('address')}}">
                                @error('address')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                                <div class="col-md-6 pt-2">
                                <label for="inputNationality" class="form-label fw-bold">@lang('localizationkeys.Nationality')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control fw-bold" style="font-size: 12px" id="inputNationality" name="nationality" placeholder="e.g. Myanmar, Thai, ..." required value="{{old('nationality')}}">
                                @error('nationality')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                            {{-- city and township --}}
                            <div class="col-md-6 py-2">
                                <select class="form-select" id="inputCity" style="font-size: 12px" name="city_id" required>
                                    <option value="" selected disabled>@lang('localizationkeys.SelectCity')</option>
                                    @foreach($cities as $city)
                                        <option value="{{ $city->id }}" {{ old('city_id') == $city->id ? 'selected' : '' }}>
                                            {{ $city->city_name }}
                                        </option>
                                    @endforeach
                                </select>
                                @error('city_id')
                                    <div class="text-danger">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-md-6 py-2">
                                <select class="form-select" id="inputTownship" name="township_id" required style="font-size: 12px">
                                    <option value="" selected disabled >@lang('localizationkeys.SelectTownship')</option>
                                    @if(old('city_id'))
                                        @foreach(App\Models\City::find(old('city_id'))?->townships ?? [] as $township)
                                            <option value="{{ $township->id }}" {{ old('township_id') == $township->id ? 'selected' : '' }}>
                                                {{ $township->township_name }}
                                            </option>
                                        @endforeach
                                    @endif
                                </select>
                                @error('township_id')
                                    <div class="text-danger">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>
                            </div> 
                            </div>

                            {{-- Teacher Information --}}
                            <div class="row ps-3" style="margin-top:20px;width:100%">
                                <div class=" col d-flex p-3 bg-white-10  " style=" border-radius: 10px; ">
                                <div class="row" style="font-size: 12px">
                                
                                <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                    <p style="color: #00A5BD;font-size:16px;font-weight:bold">@lang('localizationkeys.TeacherInfo')</p>
                                </div>
                                <div class="col-6 py-2">
                                <label for="inputAddress2" class="form-label fw-bold">@lang('localizationkeys.NRCNumber')</label>
                                <input type="text" style="font-size: 12px" class="form-control" id="inputZip" name="nrc" required value="{{old('nrc')}}" placeholder="12/PaKa(N)123456">
                                @error('nrc')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                                <div class="col-6 py-2">
                                <label for="education" class="form-label fw-bold">@lang('localizationkeys.Education')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" style="font-size: 12px" class="form-control" id="education" name="education" placeholder="eg.B.ED" value="{{old('education')}}" >
                                @error('education')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                                <div class="col-md-6 py-2">
                                <label for="inputPhone" class="form-label fw-bold">@lang('localizationkeys.Phone')</label>
                                <input type="text" style="font-size: 12px" class="form-control" id="inputPhone" name="phone" placeholder="+959 01......" required value="{{old('phone')}}">
                                @error('phone')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>
                                <div class="col-md-6 pt-2">
                                <label for="inputTeacherFees" class="form-label fw-bold">@lang('localizationkeys.Salary')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="number" style="font-size: 12px" class="form-control" id="inputTeacherFees" name="teacher_fees" required value="{{old('teacher_fees')}}" placeholder="00000.00">
                                @error('teacher_fees')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                </div>    
                            </div>
                            </div>
                            {{-- Other Information --}}
                            <div class=" col flex p-3 bg-white-10 ms-3" style=" border-radius: 10px; margin-left:2px">
                                <div class="row" style="font-size: 12px">                                
                                    <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                        <p style="color: #00A5BD;font-size:16px;font-weight:bold">@lang('localizationkeys.OtherInfo')</p>
                                    </div>
                                    <div class=" col-6 py-2">
                                        <label for="role" class="pb-2" >Role<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" id="role" style="font-size: 12px" name="role" required>
                                    <option value="" selected disabled>--</option>
                                    @foreach($roles as $role)
                                        <option value="{{ $role->name }}" {{ old('role') == $role->name ? 'selected' : '' }}>
                                            {{ $role->name }}
                                        </option>
                                    @endforeach
                                </select>
                                @error('role')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                @enderror
                                    </div>

                                    <div class=" col-6 py-2">
                                    <label for="inputRemarks" class="form-label">@lang('localizationkeys.Remarks')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <textarea type="text" style="font-size: 12px" class="form-control fw-bold" id="inputRemarks" name="remarks" required value="{{old('remarks')}}" placeholder="any notes or remarks"></textarea>
                                    @error('remarks')
                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                    @enderror
                                    </div>
                                </div>
                            </div>
                            </div>
                    </form>
                {{-- </div> --}}
            </div>
            @include('layouts.footer')
        </div>
    </div>
</div>
<script>
    document.addEventListener('DOMContentLoaded', function() {
    const citySelect = document.getElementById('inputCity');
    const townshipSelect = document.getElementById('inputTownship');

    citySelect.addEventListener('change', function() {
        const cityId = this.value;
        townshipSelect.innerHTML = '<option value="" selected disabled>Loading townships...</option>';

        if (cityId) {
            fetch(`/townships-by-city?city_id=${cityId}`)
                .then(response => response.json())
                .then(townships => {
                    townshipSelect.innerHTML = '<option value="" selected disabled>Select Township</option>';

                    townships.forEach(township => {
                        const option = document.createElement('option');
                        option.value = township.id;
                        option.textContent = township.township_name;
                        townshipSelect.appendChild(option);
                    });

                    @if(old('township_id'))
                        townshipSelect.value = "{{ old('township_id') }}";
                    @endif
                })
                .catch(error => {
                    townshipSelect.innerHTML = '<option value="" selected disabled>Error loading townships</option>';
                    console.error('Error:', error);
                });
        } else {
            townshipSelect.innerHTML = '<option value="" selected disabled>Select City First</option>';
        }
    });

    // Trigger change if city is pre-selected (form validation)
        @if(old('city_id'))
            citySelect.dispatchEvent(new Event('change'));
        @endif
    });
    $(document).ready(function(){
        $('#inputAssignToClass').change(function(){
            var classId = $(this).val();
            var url = '{{ route("get.sections.courses.by.classId", "classId") }}';
            url = url.replace('classId', classId);
            $.ajax({
                url: url,
                type: 'GET',
                dataType: 'json',
                success: function (response) {
                    if(response.sections){
                        var sectionsDropdown = $('#inputAssignToSection');
                        sectionsDropdown.empty();
                        sectionsDropdown.append($('<option>').text('Section').attr('value', 0))
                        response.sections.forEach(function(section) {
                            sectionsDropdown.append($('<option>').text(section.section_name).attr('value', section.id));
                        });
                    }
                }
            })
        });

        // Photo preview functionality
        document.getElementById('formFile').addEventListener('change', function(event) {
            const file = event.target.files[0];
            const previewImage = document.getElementById('previewImage');

            if (file) {
                const reader = new FileReader();
                reader.onload = function(e) {
                    previewImage.src = e.target.result;
                    previewImage.style.display = 'block';
                };
                reader.readAsDataURL(file);
            } else {
                previewImage.src = '/public/preview.svg';
            }
        });
    });
</script>
@endsection
