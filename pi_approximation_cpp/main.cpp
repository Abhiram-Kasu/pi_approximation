#include <cstdint>
#include <random>

namespace {
template <typename Real, typename Generator, typename Distribution>
Real approximate_pi_impl(int num_points, Generator &rng, Distribution &dist) {
  if (num_points <= 0) {
    return Real{0};
  }

  std::uint64_t inside_circle = 0;
  for (int i = 0; i < num_points; ++i) {
    const Real x = dist(rng);
    const Real y = dist(rng);
    if (x * x + y * y <= Real{1}) {
      ++inside_circle;
    }
  }

  return Real{4} * static_cast<Real>(inside_circle) /
         static_cast<Real>(num_points);
}
} // namespace

extern "C" double approximate_pi_double(int num_points) {
  thread_local std::mt19937_64 rng{std::random_device{}()};
  thread_local std::uniform_real_distribution<double> dist(0.0, 1.0);
  return approximate_pi_impl<double>(num_points, rng, dist);
}

extern "C" float approximate_pi_float(int num_points) {
  thread_local std::mt19937 rng{std::random_device{}()};
  thread_local std::uniform_real_distribution<float> dist(0.0f, 1.0f);
  return approximate_pi_impl<float>(num_points, rng, dist);
}
