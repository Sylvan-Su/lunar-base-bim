import numpy as np, os
M = r"D:\Desktop\BIM课程\models"
for n in ("top","soil_base","ejecta_base","model_base"):
    p = np.loadtxt(os.path.join(M,"surface_%s.csv"%n), delimiter=",", encoding="utf-8")
    k = int(round(len(p)**0.5)); g = p.reshape(k,k,3)[::2,::2,:]
    flat = g.reshape(-1,3)
    np.savetxt(os.path.join(M,"surface_%s_100m.csv"%n), flat, fmt="%.3f", delimiter=",")
    print("surface_%s_100m.csv  %d 点" % (n, len(flat)))
